using Application.DTOs.Custos;

namespace Web.Shared.Services.Api {

    public interface ICustoApiService {
        Task<CustoFrotaDto?> GetCustoFrotaAsync(DateTime dataInicio, DateTime dataFim);
        Task<CustoVeiculoDetalhadoDto?> GetCustoVeiculoAsync(Guid veiculoId, DateTime dataInicio, DateTime dataFim);
        Task<CustoComparativoDto?> GetComparativoAsync(DateTime dataInicio, DateTime dataFim);
        Task<CustoHistoricoDto?> GetHistoricoAsync(int meses = 6);
    }
}
