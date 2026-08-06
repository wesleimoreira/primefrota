using Application.DTOs.Custos;
using Application.DTOs.Relatorios;

namespace Web.Shared.Services.Api {

    public interface IRelatorioApiService {
        Task<ResumoFrotaDto?> GetResumoFrotaAsync();
        Task<CustoFrotaDto?> GetCustoFrotaMesAtualAsync();
        Task<List<DocumentoVencendoDto>> GetDocumentosVencendoAsync();
        Task<List<ConsumoMedioDto>> GetConsumoMedioAsync();
        Task<List<CustoPorVeiculoDto>> GetCustosPorVeiculoAsync(DateTime dataInicio, DateTime dataFim);
    }
}
