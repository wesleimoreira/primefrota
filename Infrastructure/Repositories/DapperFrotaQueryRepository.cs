using Application.DTOs.Custos;
using Application.DTOs.Relatorios;
using Application.Interfaces;
using Dapper;
using Domain.Enums;
using Microsoft.Extensions.Configuration;
using Npgsql;

namespace Infrastructure.Repositories {
    /// <summary>
    /// Implementação Dapper de consultas analíticas pesadas.
    /// Regra de ouro: TODO método adiciona WHERE "EmpresaId" = @EmpresaId — sem exceção.
    /// </summary>
    public class DapperFrotaQueryRepository(IConfiguration configuration, ITenantService tenantService) : IFrotaQueryRepository {

        private readonly string _cs = configuration.GetConnectionString("DefaultConnection") ?? throw new InvalidOperationException("DefaultConnection não configurada.");

        // Retorna null se não há tenant (seed/background) → chamador retorna empty/default.
        private Guid? EmpresaId => tenantService.GetEmpresaId();

        private NpgsqlConnection Open() {
            var conn = new NpgsqlConnection(_cs);
            conn.Open();
            return conn;
        }

        // ─────────────────────────────────────────────────────────────────────
        // Resumo da frota — 4 COUNTs em uma única query com CTEs
        // ─────────────────────────────────────────────────────────────────────
        public async Task<ResumoFrotaDto> GetResumoFrotaAsync() {
            if (EmpresaId is null)
                return new ResumoFrotaDto(0, 0, 0, 0, 0, 0, 0, 0, 0);

            const string sql = """
                WITH v AS (
                    SELECT "Status"
                    FROM   "Veiculos"
                    WHERE  "EmpresaId" = @EmpresaId
                ),
                m AS (
                    SELECT "Status"
                    FROM   "Motoristas"
                    WHERE  "EmpresaId" = @EmpresaId
                )
                SELECT
                    (SELECT COUNT(*) FROM v)                           AS "TotalVeiculos",
                    (SELECT COUNT(*) FROM v WHERE "Status" = 1)        AS "VeiculosAtivos",
                    (SELECT COUNT(*) FROM v WHERE "Status" = 2)        AS "VeiculosEmManutencao",
                    (SELECT COUNT(*) FROM v WHERE "Status" = 3)        AS "VeiculosDesativados",
                    (SELECT COUNT(*) FROM m)                           AS "TotalMotoristas",
                    (SELECT COUNT(*) FROM m WHERE "Status" = 1)        AS "MotoristasAtivos",
                    (SELECT COUNT(*) FROM m WHERE "Status" = 2)        AS "MotoristasInativos",
                    (SELECT COUNT(*) FROM "Viagens"
                     WHERE "EmpresaId" = @EmpresaId AND "Status" = 1) AS "ViagensAtivas",
                    (SELECT COUNT(*) FROM "Manutencoes"
                     WHERE "EmpresaId" = @EmpresaId
                       AND "DataSaida" IS NULL)                        AS "ManutencoesAtivas"
                """;

            await using NpgsqlConnection conn = Open();
            dynamic row = await conn.QuerySingleAsync(sql, new { EmpresaId });

            return new ResumoFrotaDto(
                (int)row.TotalVeiculos,
                (int)row.VeiculosAtivos,
                (int)row.VeiculosEmManutencao,
                (int)row.VeiculosDesativados,
                (int)row.TotalMotoristas,
                (int)row.MotoristasAtivos,
                (int)row.MotoristasInativos,
                (int)row.ViagensAtivas,
                (int)row.ManutencoesAtivas);
        }

        // ─────────────────────────────────────────────────────────────────────
        // Custo por veículo — subqueries laterais evitam produto cartesiano
        // ─────────────────────────────────────────────────────────────────────
        public async Task<IEnumerable<CustoPorVeiculoDto>> GetCustosPorVeiculoAsync(
            DateTime dataInicio, DateTime dataFim) {

            if (EmpresaId is null) return [];

            const string sql = """
                SELECT
                    v."Id"                              AS "VeiculoId",
                    v."Placa",
                    v."Modelo",
                    COALESCE(ab."Total", 0)             AS "TotalAbastecimentos",
                    COALESCE(ma."Total", 0)             AS "TotalManutencoes",
                    COALESCE(mu."Total", 0)             AS "TotalMultas",
                    COALESCE(ab."Total", 0)
                        + COALESCE(ma."Total", 0)
                        + COALESCE(mu."Total", 0)       AS "CustoTotal"
                FROM "Veiculos" v
                LEFT JOIN (
                    SELECT "VeiculoId", SUM("ValorTotal") AS "Total"
                    FROM   "Abastecimentos"
                    WHERE  "EmpresaId" = @EmpresaId
                      AND  "Data" BETWEEN @DataInicio AND @DataFim
                    GROUP  BY "VeiculoId"
                ) ab ON ab."VeiculoId" = v."Id"
                LEFT JOIN (
                    SELECT "VeiculoId",
                           SUM(COALESCE("CustoFinal", "CustoEstimado")) AS "Total"
                    FROM   "Manutencoes"
                    WHERE  "EmpresaId" = @EmpresaId
                      AND  "DataEntrada" BETWEEN @DataInicio AND @DataFim
                    GROUP  BY "VeiculoId"
                ) ma ON ma."VeiculoId" = v."Id"
                LEFT JOIN (
                    SELECT "VeiculoId", SUM("Valor") AS "Total"
                    FROM   "Multas"
                    WHERE  "EmpresaId" = @EmpresaId
                      AND  "DataOcorrencia" BETWEEN @DataInicio AND @DataFim
                    GROUP  BY "VeiculoId"
                ) mu ON mu."VeiculoId" = v."Id"
                WHERE v."EmpresaId" = @EmpresaId
                  AND (COALESCE(ab."Total", 0) + COALESCE(ma."Total", 0) + COALESCE(mu."Total", 0)) > 0
                ORDER BY "CustoTotal" DESC
                """;

            await using NpgsqlConnection conn = Open();
            return await conn.QueryAsync<CustoPorVeiculoDto>(
                sql, new { EmpresaId, DataInicio = dataInicio, DataFim = dataFim });
        }

        // ─────────────────────────────────────────────────────────────────────
        // Consumo médio — PARTITION BY + ROW_NUMBER para km entre 1º e último
        // ─────────────────────────────────────────────────────────────────────
        public async Task<IEnumerable<ConsumoMedioDto>> GetConsumoMedioAsync() {
            if (EmpresaId is null) return [];

            const string sql = """
                WITH ordenado AS (
                    SELECT
                        "VeiculoId",
                        "QuilometragemAtual",
                        "Litros",
                        ROW_NUMBER() OVER (PARTITION BY "VeiculoId" ORDER BY "QuilometragemAtual") AS rn,
                        COUNT(*)     OVER (PARTITION BY "VeiculoId")                               AS total
                    FROM "Abastecimentos"
                    WHERE "EmpresaId" = @EmpresaId
                ),
                stats AS (
                    SELECT
                        "VeiculoId",
                        (MAX("QuilometragemAtual") - MIN("QuilometragemAtual"))        AS "TotalKm",
                        SUM("Litros") FILTER (WHERE rn > 1)                            AS "TotalLitros",
                        MAX(total)                                                      AS cnt
                    FROM ordenado
                    GROUP BY "VeiculoId"
                    HAVING MAX(total) >= 2
                       AND (MAX("QuilometragemAtual") - MIN("QuilometragemAtual")) > 0
                       AND SUM("Litros") FILTER (WHERE rn > 1) > 0
                )
                SELECT
                    v."Id"                                                 AS "VeiculoId",
                    v."Placa",
                    v."Modelo",
                    s."TotalKm",
                    s."TotalLitros",
                    ROUND(s."TotalKm" / s."TotalLitros", 2)               AS "ConsumoMedioKmL"
                FROM stats s
                JOIN "Veiculos" v ON v."Id" = s."VeiculoId"
                                 AND v."EmpresaId" = @EmpresaId
                ORDER BY "ConsumoMedioKmL" DESC
                """;

            await using NpgsqlConnection conn = Open();
            return await conn.QueryAsync<ConsumoMedioDto>(sql, new { EmpresaId });
        }

        // ─────────────────────────────────────────────────────────────────────
        // Multas por motorista — GROUP BY simples
        // ─────────────────────────────────────────────────────────────────────
        public async Task<IEnumerable<MultasPorMotoristaDto>> GetMultasPorPeriodoAsync(
            DateTime dataInicio, DateTime dataFim) {

            if (EmpresaId is null) return [];

            const string sql = """
                SELECT
                    m."MotoristaId",
                    mo."Nome",
                    COUNT(*)::int       AS "Quantidade",
                    SUM(m."Pontos")::int AS "TotalPontos",
                    SUM(m."Valor")      AS "ValorTotal"
                FROM "Multas" m
                JOIN "Motoristas" mo ON mo."Id" = m."MotoristaId"
                WHERE m."EmpresaId" = @EmpresaId
                  AND m."DataOcorrencia" BETWEEN @DataInicio AND @DataFim
                GROUP BY m."MotoristaId", mo."Nome"
                ORDER BY "ValorTotal" DESC
                """;

            await using NpgsqlConnection conn = Open();
            return await conn.QueryAsync<MultasPorMotoristaDto>(
                sql, new { EmpresaId, DataInicio = dataInicio, DataFim = dataFim });
        }

        // ─────────────────────────────────────────────────────────────────────
        // Custo total da frota — CTE único evita múltiplos round-trips
        // ─────────────────────────────────────────────────────────────────────
        public async Task<CustoFrotaDto> GetCustoFrotaAsync(DateTime dataInicio, DateTime dataFim) {
            if (EmpresaId is null)
                return new CustoFrotaDto(0, 0, 0, 0, 0, 0);

            const string sql = """
                WITH ab AS (
                    SELECT COALESCE(SUM("ValorTotal"), 0) AS total
                    FROM   "Abastecimentos"
                    WHERE  "EmpresaId" = @EmpresaId
                      AND  "Data" BETWEEN @DataInicio AND @DataFim
                ),
                ma AS (
                    SELECT COALESCE(SUM(COALESCE("CustoFinal", "CustoEstimado")), 0) AS total
                    FROM   "Manutencoes"
                    WHERE  "EmpresaId" = @EmpresaId
                      AND  "DataEntrada" BETWEEN @DataInicio AND @DataFim
                ),
                mu AS (
                    SELECT COALESCE(SUM("Valor"), 0) AS total
                    FROM   "Multas"
                    WHERE  "EmpresaId" = @EmpresaId
                      AND  "DataOcorrencia" BETWEEN @DataInicio AND @DataFim
                ),
                vcc AS (
                    SELECT COUNT(DISTINCT vid)::int AS cnt FROM (
                        SELECT "VeiculoId" AS vid FROM "Abastecimentos"
                        WHERE  "EmpresaId" = @EmpresaId AND "Data" BETWEEN @DataInicio AND @DataFim
                        UNION
                        SELECT "VeiculoId" FROM "Manutencoes"
                        WHERE  "EmpresaId" = @EmpresaId AND "DataEntrada" BETWEEN @DataInicio AND @DataFim
                        UNION
                        SELECT "VeiculoId" FROM "Multas"
                        WHERE  "EmpresaId" = @EmpresaId AND "DataOcorrencia" BETWEEN @DataInicio AND @DataFim
                    ) s
                )
                SELECT
                    ab.total  AS "TotalAbastecimentos",
                    ma.total  AS "TotalManutencoes",
                    mu.total  AS "TotalMultas",
                    vcc.cnt   AS "TotalVeiculos"
                FROM ab, ma, mu, vcc
                """;

            await using NpgsqlConnection conn = Open();
            dynamic row = await conn.QuerySingleAsync(sql,
                new { EmpresaId, DataInicio = dataInicio, DataFim = dataFim });

            decimal totalA = (decimal)row.TotalAbastecimentos;
            decimal totalM = (decimal)row.TotalManutencoes;
            decimal totalMu = (decimal)row.TotalMultas;
            decimal total = totalA + totalM + totalMu;
            int nv = (int)row.TotalVeiculos;
            decimal medio = nv > 0 ? Math.Round(total / nv, 2) : 0m;

            return new CustoFrotaDto(totalA, totalM, totalMu, total, nv, medio);
        }

        // ─────────────────────────────────────────────────────────────────────
        // Comparativo entre veículos — mesma estrutura de GetCustosPorVeiculo
        // ─────────────────────────────────────────────────────────────────────
        public async Task<List<CustoComparativoItemDto>> GetComparativoItemsAsync(
            DateTime dataInicio, DateTime dataFim) {

            if (EmpresaId is null) return [];

            const string sql = """
                SELECT
                    v."Id"                              AS "VeiculoId",
                    v."Placa",
                    v."Modelo",
                    COALESCE(ab."Total", 0)             AS "TotalAbastecimentos",
                    COALESCE(ma."Total", 0)             AS "TotalManutencoes",
                    COALESCE(mu."Total", 0)             AS "TotalMultas",
                    COALESCE(ab."Total", 0)
                        + COALESCE(ma."Total", 0)
                        + COALESCE(mu."Total", 0)       AS "CustoTotal"
                FROM "Veiculos" v
                LEFT JOIN (
                    SELECT "VeiculoId", SUM("ValorTotal") AS "Total"
                    FROM   "Abastecimentos"
                    WHERE  "EmpresaId" = @EmpresaId
                      AND  "Data" BETWEEN @DataInicio AND @DataFim
                    GROUP  BY "VeiculoId"
                ) ab ON ab."VeiculoId" = v."Id"
                LEFT JOIN (
                    SELECT "VeiculoId",
                           SUM(COALESCE("CustoFinal", "CustoEstimado")) AS "Total"
                    FROM   "Manutencoes"
                    WHERE  "EmpresaId" = @EmpresaId
                      AND  "DataEntrada" BETWEEN @DataInicio AND @DataFim
                    GROUP  BY "VeiculoId"
                ) ma ON ma."VeiculoId" = v."Id"
                LEFT JOIN (
                    SELECT "VeiculoId", SUM("Valor") AS "Total"
                    FROM   "Multas"
                    WHERE  "EmpresaId" = @EmpresaId
                      AND  "DataOcorrencia" BETWEEN @DataInicio AND @DataFim
                    GROUP  BY "VeiculoId"
                ) mu ON mu."VeiculoId" = v."Id"
                WHERE v."EmpresaId" = @EmpresaId
                  AND (COALESCE(ab."Total", 0) + COALESCE(ma."Total", 0) + COALESCE(mu."Total", 0)) > 0
                ORDER BY "CustoTotal" DESC
                """;

            await using var conn = Open();
            IEnumerable<CustoComparativoItemDto> rows = await conn.QueryAsync<CustoComparativoItemDto>(
                sql, new { EmpresaId, DataInicio = dataInicio, DataFim = dataFim });
            return [.. rows];
        }

        // ─────────────────────────────────────────────────────────────────────
        // Histórico mensal — generate_series garante 1 linha por mês mesmo sem dados
        // ─────────────────────────────────────────────────────────────────────
        public async Task<List<CustoHistoricoItemDto>> GetHistoricoMensalAsync(int meses) {
            if (EmpresaId is null) return [];

            const string sql = """
                SELECT
                    EXTRACT(YEAR  FROM gs)::int                                          AS "Ano",
                    EXTRACT(MONTH FROM gs)::int                                          AS "Mes",
                    COALESCE(ab.total, 0)                                                AS "TotalAbastecimentos",
                    COALESCE(ma.total, 0)                                                AS "TotalManutencoes",
                    COALESCE(mu.total, 0)                                                AS "TotalMultas",
                    COALESCE(ab.total,0) + COALESCE(ma.total,0) + COALESCE(mu.total,0)  AS "CustoTotal"
                FROM generate_series(
                    DATE_TRUNC('month', NOW()) - ((@Meses - 1) || ' months')::interval,
                    DATE_TRUNC('month', NOW()),
                    '1 month'::interval
                ) gs
                LEFT JOIN (
                    SELECT DATE_TRUNC('month', "Data") AS mes, SUM("ValorTotal") AS total
                    FROM   "Abastecimentos"
                    WHERE  "EmpresaId" = @EmpresaId
                    GROUP  BY mes
                ) ab ON ab.mes = gs
                LEFT JOIN (
                    SELECT DATE_TRUNC('month', "DataEntrada") AS mes,
                           SUM(COALESCE("CustoFinal", "CustoEstimado")) AS total
                    FROM   "Manutencoes"
                    WHERE  "EmpresaId" = @EmpresaId
                    GROUP  BY mes
                ) ma ON ma.mes = gs
                LEFT JOIN (
                    SELECT DATE_TRUNC('month', "DataOcorrencia") AS mes, SUM("Valor") AS total
                    FROM   "Multas"
                    WHERE  "EmpresaId" = @EmpresaId
                    GROUP  BY mes
                ) mu ON mu.mes = gs
                ORDER BY gs ASC
                """;

            await using NpgsqlConnection conn = Open();
            IEnumerable<CustoHistoricoItemDto> rows = await conn.QueryAsync<CustoHistoricoItemDto>(sql, new { EmpresaId, Meses = meses });
            return [.. rows];
        }

        // ─────────────────────────────────────────────────────────────────────
        // Itens de custo de um veículo — UNION ALL dos 3 tipos, filtrado por veículo
        // ─────────────────────────────────────────────────────────────────────
        public async Task<List<CustoItemDto>> GetCustoVeiculoItemsAsync(Guid veiculoId, DateTime dataInicio, DateTime dataFim) {

            if (EmpresaId is null) return [];

            const string sql = """
                SELECT
                    CONCAT('Abastecimento - ', "Litros"::text, 'L') AS "Descricao",
                    "Data",
                    "ValorTotal"                                     AS "Valor",
                    'Abastecimento'                                  AS "Categoria"
                FROM "Abastecimentos"
                WHERE "EmpresaId" = @EmpresaId
                  AND "VeiculoId" = @VeiculoId
                  AND "Data" BETWEEN @DataInicio AND @DataFim
                UNION ALL
                SELECT
                    "Descricao",
                    "DataEntrada"                                    AS "Data",
                    COALESCE("CustoFinal", "CustoEstimado")         AS "Valor",
                    'Manutenção'                                     AS "Categoria"
                FROM "Manutencoes"
                WHERE "EmpresaId" = @EmpresaId
                  AND "VeiculoId" = @VeiculoId
                  AND "DataEntrada" BETWEEN @DataInicio AND @DataFim
                UNION ALL
                SELECT
                    "Descricao",
                    "DataOcorrencia"                                 AS "Data",
                    "Valor",
                    'Multa'                                          AS "Categoria"
                FROM "Multas"
                WHERE "EmpresaId" = @EmpresaId
                  AND "VeiculoId" = @VeiculoId
                  AND "DataOcorrencia" BETWEEN @DataInicio AND @DataFim
                ORDER BY "Data" DESC
                """;

            await using NpgsqlConnection conn = Open();
            IEnumerable<CustoItemDto> rows = await conn.QueryAsync<CustoItemDto>(sql, new { EmpresaId, VeiculoId = veiculoId, DataInicio = dataInicio, DataFim = dataFim });
            return [.. rows];
        }

        // ─────────────────────────────────────────────────────────────────────
        // Contadores de limite — TipoPlano + total de veículos e usuários ativos
        // ─────────────────────────────────────────────────────────────────────
        public async Task<(TipoPlano Plano, int TotalVeiculos, int TotalUsuarios, int TotalMotoristas)> GetContadoresLimiteAsync() {
            if (EmpresaId is null) return (TipoPlano.Trial, 0, 0, 0);

            const string sql = """
                SELECT
                    e."Plano"                                                            AS "Plano",
                    (SELECT COUNT(*)::int FROM "Veiculos"
                     WHERE "EmpresaId" = @EmpresaId AND "Status" != 3)                  AS "TotalVeiculos",
                    (SELECT COUNT(*)::int FROM "AspNetUsers"
                     WHERE "EmpresaId" = @EmpresaId AND "Ativo" = true
                       AND "MotoristaId" IS NULL)                                        AS "TotalUsuarios",
                    (SELECT COUNT(*)::int FROM "Motoristas"
                     WHERE "EmpresaId" = @EmpresaId AND "Status" = 1)                   AS "TotalMotoristas"
                FROM "Empresas" e
                WHERE e."Id" = @EmpresaId
                """;

            await using NpgsqlConnection conn = Open();
            dynamic row = await conn.QuerySingleAsync(sql, new { EmpresaId });
            return ((TipoPlano)(int)row.Plano, (int)row.TotalVeiculos, (int)row.TotalUsuarios, (int)row.TotalMotoristas);
        }
    }
}
