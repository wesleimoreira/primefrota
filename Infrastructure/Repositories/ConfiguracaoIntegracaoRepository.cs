using Domain.Entities;
using Domain.Enums;
using Domain.Interfaces;
using Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Repositories {
    public class ConfiguracaoIntegracaoRepository(AppDbContext context) : IConfiguracaoIntegracaoRepository {
        public async Task<ConfiguracaoIntegracao?> GetByTipoAsync(TipoIntegracao tipo) {
            return await context.ConfiguracoesIntegracao
                .FirstOrDefaultAsync(c => c.Tipo == tipo);
        }

        public async Task<IEnumerable<ConfiguracaoIntegracao>> GetAllAsync() {
            return await context.ConfiguracoesIntegracao.ToListAsync();
        }

        public async Task AddOrUpdateAsync(ConfiguracaoIntegracao config) {
            ConfiguracaoIntegracao? existente = await context.ConfiguracoesIntegracao
                .FirstOrDefaultAsync(c => c.Tipo == config.Tipo);

            if (existente == null) {
                await context.ConfiguracoesIntegracao.AddAsync(config);
            }
            else {
                context.Entry(existente).CurrentValues.SetValues(config);
            }

            await context.SaveChangesAsync();
        }
    }
}
