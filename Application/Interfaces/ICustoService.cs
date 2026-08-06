using Application.DTOs.Custos;

namespace Application.Interfaces {
    public interface ICustoService {
        Task<CustoVeiculoDetalhadoDto> GetCustoVeiculoAsync(Guid veiculoId, DateTime dataInicio, DateTime dataFim);
        Task<CustoFrotaDto> GetCustoFrotaAsync(DateTime dataInicio, DateTime dataFim);
        Task<CustoComparativoDto> GetComparativoAsync(DateTime dataInicio, DateTime dataFim);
        Task<CustoHistoricoDto> GetHistoricoAsync(int meses = 6);
    }
}
