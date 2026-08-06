using Domain.Entities;
using Domain.Enums;

namespace Domain.Interfaces {
    public interface IConfiguracaoIntegracaoRepository {
        Task<ConfiguracaoIntegracao?> GetByTipoAsync(TipoIntegracao tipo);
        Task<IEnumerable<ConfiguracaoIntegracao>> GetAllAsync();
        Task AddOrUpdateAsync(ConfiguracaoIntegracao config);
    }
}
