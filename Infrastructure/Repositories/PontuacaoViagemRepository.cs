using Domain.Entities;
using Domain.Interfaces;
using Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Repositories {
    public class PontuacaoViagemRepository(AppDbContext context) : IPontuacaoViagemRepository {
        public async Task<PontuacaoViagem?> GetByViagemAsync(Guid viagemId) {
            return await context.PontuacoesViagem
                .FirstOrDefaultAsync(p => p.ViagemId == viagemId);
        }

        public async Task<IEnumerable<PontuacaoViagem>> GetByMotoristaAsync(Guid motoristaId) {
            return await context.PontuacoesViagem
                .Where(p => p.MotoristaId == motoristaId)
                .OrderByDescending(p => p.CreatedAt)
                .ToListAsync();
        }

        public async Task<IEnumerable<PontuacaoViagem>> GetAllAsync() {
            return await context.PontuacoesViagem.ToListAsync();
        }

        public async Task AddAsync(PontuacaoViagem pontuacao) {
            await context.PontuacoesViagem.AddAsync(pontuacao);
            await context.SaveChangesAsync();
        }
    }
}
