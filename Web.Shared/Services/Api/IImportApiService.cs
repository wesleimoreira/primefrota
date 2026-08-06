using Application.DTOs.Import;

namespace Web.Shared.Services.Api {

    public interface IImportApiService {
        Task<ImportResultDto?> ValidarAsync(string entidade, Stream arquivo, string nomeArquivo);
        Task<ImportResultDto?> ImportarAsync(string entidade, Stream arquivo, string nomeArquivo);
        Task<byte[]?> BaixarTemplateAsync(string entidade, string formato);
    }
}
