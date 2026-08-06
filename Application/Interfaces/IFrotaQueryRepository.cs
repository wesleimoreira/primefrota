using Application.DTOs.Custos;
using Application.DTOs.Relatorios;
using Domain.Enums;

namespace Application.Interfaces {
    /// <summary>
    /// Consultas de leitura pesadas (relatórios, custos, resumos) executadas via
    /// Dapper com SQL nativo — evita carregar coleções inteiras em memória via EF Core.
    /// Todas as queries recebem o EmpresaId implicitamente via ITenantService.
    /// </summary>
    public interface IFrotaQueryRepository {
        // ── Relatórios ────────────────────────────────────────────────────────
        Task<ResumoFrotaDto> GetResumoFrotaAsync();
        Task<IEnumerable<CustoPorVeiculoDto>> GetCustosPorVeiculoAsync(DateTime dataInicio, DateTime dataFim);
        Task<IEnumerable<ConsumoMedioDto>> GetConsumoMedioAsync();
        Task<IEnumerable<MultasPorMotoristaDto>> GetMultasPorPeriodoAsync(DateTime dataInicio, DateTime dataFim);

        // ── Custos ────────────────────────────────────────────────────────────
        Task<CustoFrotaDto> GetCustoFrotaAsync(DateTime dataInicio, DateTime dataFim);
        Task<List<CustoComparativoItemDto>> GetComparativoItemsAsync(DateTime dataInicio, DateTime dataFim);
        Task<List<CustoItemDto>> GetCustoVeiculoItemsAsync(Guid veiculoId, DateTime dataInicio, DateTime dataFim);
        Task<List<CustoHistoricoItemDto>> GetHistoricoMensalAsync(int meses);

        // ── Limites de plano ─────────────────────────────────────────────────
        Task<(TipoPlano Plano, int TotalVeiculos, int TotalUsuarios, int TotalMotoristas)> GetContadoresLimiteAsync();
    }
}
