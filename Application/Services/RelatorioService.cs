using Application.DTOs.Relatorios;
using Application.Interfaces;
using Domain.Entities;
using Domain.Interfaces;

namespace Application.Services {
    public class RelatorioService(IFrotaQueryRepository query, IVeiculoRepository veiculoRepository) : IRelatorioService {

        // Custo por veículo: subqueries laterais no Postgres — sem produto cartesiano
        public Task<IEnumerable<CustoPorVeiculoDto>> GetCustosPorVeiculoAsync(DateTime dataInicio, DateTime dataFim) => query.GetCustosPorVeiculoAsync(dataInicio, dataFim);

        // Consumo médio: PARTITION BY + ROW_NUMBER — km entre 1º e último abastecimento
        public Task<IEnumerable<ConsumoMedioDto>> GetConsumoMedioAsync() => query.GetConsumoMedioAsync();

        // Multas por motorista: GROUP BY em SQL — sem GroupBy em memória
        public Task<IEnumerable<MultasPorMotoristaDto>> GetMultasPorPeriodoAsync(DateTime dataInicio, DateTime dataFim) => query.GetMultasPorPeriodoAsync(dataInicio, dataFim);

        // Documentos vencendo: usa computed property do domain entity — mantido em EF Core.
        // Veículos são poucos por empresa; custo de carregar a coleção é aceitável.
        public async Task<IEnumerable<DocumentoVencendoDto>> GetDocumentosVencendoAsync() {
            IEnumerable<Veiculo> veiculos = await veiculoRepository.GetAllAsync();
            return veiculos
                .Where(v => v.DocumentosProximosVencimento.Count != 0)
                .Select(v => new DocumentoVencendoDto(v.Id, v.Placa, v.Modelo, v.DocumentosProximosVencimento));
        }

        // Resumo da frota: 4 COUNTs em uma única CTE — sem 4 GetAllAsync separados
        public Task<ResumoFrotaDto> GetResumoFrotaAsync()
            => query.GetResumoFrotaAsync();
    }
}
