using Application.DTOs.Custos;
using Application.Interfaces;
using Domain.Entities;
using Domain.Exceptions;
using Domain.Interfaces;

namespace Application.Services {
    public class CustoService(IFrotaQueryRepository query, IVeiculoRepository veiculoRepository) : ICustoService {

        // Custo detalhado de um veículo: UNION ALL em SQL — sem 3 GetByPeriodo separados
        public async Task<CustoVeiculoDetalhadoDto> GetCustoVeiculoAsync(Guid veiculoId, DateTime dataInicio, DateTime dataFim) {

            Veiculo veiculo = await veiculoRepository.GetByIdAsync(veiculoId) ?? throw new DomainException("Veículo não encontrado.");
            List<CustoItemDto> itens = await query.GetCustoVeiculoItemsAsync(veiculoId, dataInicio, dataFim);

            decimal totalA = itens.Where(i => i.Categoria == "Abastecimento").Sum(i => i.Valor);
            decimal totalM = itens.Where(i => i.Categoria == "Manutenção").Sum(i => i.Valor);
            decimal totalMu = itens.Where(i => i.Categoria == "Multa").Sum(i => i.Valor);

            return new CustoVeiculoDetalhadoDto(
                veiculo.Id, (string)veiculo.Placa, veiculo.Modelo,
                totalA, totalM, totalMu,
                totalA + totalM + totalMu,
                itens);
        }

        // Custo total da frota: CTE único — sem 3 GetByPeriodo separados
        public Task<CustoFrotaDto> GetCustoFrotaAsync(DateTime dataInicio, DateTime dataFim) => query.GetCustoFrotaAsync(dataInicio, dataFim);

        // Comparativo entre veículos: subqueries laterais — sem produto cartesiano
        public async Task<CustoComparativoDto> GetComparativoAsync(DateTime dataInicio, DateTime dataFim) {
            List<CustoComparativoItemDto> items = await query.GetComparativoItemsAsync(dataInicio, dataFim);
            return new CustoComparativoDto(dataInicio, dataFim, items);
        }

        // Histórico mensal: últimos N meses, 1 linha por mês via generate_series
        public async Task<CustoHistoricoDto> GetHistoricoAsync(int meses = 6) {
            List<CustoHistoricoItemDto> itens = await query.GetHistoricoMensalAsync(meses);
            return new CustoHistoricoDto(itens);
        }
    }
}
