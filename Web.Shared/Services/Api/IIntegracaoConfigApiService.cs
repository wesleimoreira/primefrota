using Application.DTOs.Integracoes;
using Domain.Enums;
using Web.Shared.Models;

namespace Web.Shared.Services.Api {

    public interface IIntegracaoConfigApiService {
        Task<List<ConfiguracaoIntegracaoDto>> GetAllAsync();
        Task<ConfiguracaoIntegracaoDto?> GetByTipoAsync(TipoIntegracao tipo);
        Task<ApiResult> SalvarAsync(SalvarIntegracaoDto dto);
        Task<TesteIntegracaoResultDto?> TestarAsync(TipoIntegracao tipo);
    }
}
