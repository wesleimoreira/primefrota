using Application.DTOs.Relatorios;

namespace Application.Interfaces {
    public interface IRelatorioService {
        Task<IEnumerable<CustoPorVeiculoDto>> GetCustosPorVeiculoAsync(DateTime dataInicio, DateTime dataFim);
        Task<IEnumerable<ConsumoMedioDto>> GetConsumoMedioAsync();
        Task<IEnumerable<MultasPorMotoristaDto>> GetMultasPorPeriodoAsync(DateTime dataInicio, DateTime dataFim);
        Task<IEnumerable<DocumentoVencendoDto>> GetDocumentosVencendoAsync();
        Task<ResumoFrotaDto> GetResumoFrotaAsync();
    }
}
