using Application.DTOs.Import;

namespace Application.Interfaces {
    public interface IImportService {
        Task<ImportResultDto> ValidarVeiculosAsync(Stream arquivo, string formato);
        Task<ImportResultDto> ImportarVeiculosAsync(Stream arquivo, string formato);
        Task<ImportResultDto> ValidarMotoristasAsync(Stream arquivo, string formato);
        Task<ImportResultDto> ImportarMotoristasAsync(Stream arquivo, string formato);
        Task<ImportResultDto> ValidarMultasAsync(Stream arquivo, string formato);
        Task<ImportResultDto> ImportarMultasAsync(Stream arquivo, string formato);
        Task<byte[]> GerarTemplateAsync(string entidade, string formato);
    }
}
