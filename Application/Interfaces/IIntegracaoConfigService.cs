using Application.DTOs.Integracoes;
using Domain.Enums;

namespace Application.Interfaces {
    public interface IIntegracaoConfigService {
        Task<List<ConfiguracaoIntegracaoDto>> GetAllAsync();
        Task<ConfiguracaoIntegracaoDto?> GetByTipoAsync(TipoIntegracao tipo);
        Task SalvarAsync(SalvarIntegracaoDto dto);
        Task<TesteIntegracaoResultDto> TestarConexaoAsync(TipoIntegracao tipo);
    }
}
