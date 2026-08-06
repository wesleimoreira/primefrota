using Domain.Entities;
using Domain.Interfaces;
using Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Repositories {
    public class PontoGPSRepository(AppDbContext context) : IPontoGPSRepository {
        public async Task<IEnumerable<PontoGPS>> GetByViagemAsync(Guid viagemId) {
            return await context.PontosGPS
                .Where(p => p.ViagemId == viagemId)
                .OrderBy(p => p.Timestamp)
                .ToListAsync();
        }

        public async Task<PontoGPS?> GetUltimoPontoVeiculoAsync(Guid veiculoId) {
            return await context.PontosGPS
                .Where(p => p.VeiculoId == veiculoId)
                .OrderByDescending(p => p.Timestamp)
                .FirstOrDefaultAsync();
        }

        public async Task AddAsync(PontoGPS ponto) {
            await context.PontosGPS.AddAsync(ponto);
            await context.SaveChangesAsync();
        }

        public async Task AddRangeAsync(IEnumerable<PontoGPS> pontos) {
            await context.PontosGPS.AddRangeAsync(pontos);
            await context.SaveChangesAsync();
        }
    }
}
