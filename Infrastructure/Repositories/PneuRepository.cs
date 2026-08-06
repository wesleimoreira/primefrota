using Domain.Entities;
using Domain.Enums;
using Domain.Interfaces;
using Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Repositories {
    public class PneuRepository(AppDbContext context) : IPneuRepository {
        private readonly AppDbContext _context = context;

        public async Task AddAsync(Pneu pneu) {
            await _context.Pneus.AddAsync(pneu);
        }

        public async Task<Pneu?> GetByIdAsync(Guid id) {
            return await _context.Pneus
                .Include(p => p.Veiculo)
                .FirstOrDefaultAsync(p => p.Id == id);
        }

        public async Task<IEnumerable<Pneu>> GetAllAsync() {
            return await _context.Pneus
                .Include(p => p.Veiculo)
                .OrderBy(p => p.Status)
                .ToListAsync();
        }

        public async Task<IEnumerable<Pneu>> GetByVeiculoIdAsync(Guid veiculoId) {
            return await _context.Pneus
                .Include(p => p.Veiculo)
                .Where(p => p.VeiculoId == veiculoId)
                .ToListAsync();
        }

        public async Task<IEnumerable<Pneu>> GetEmEstoqueAsync() {
            return await _context.Pneus
                .Where(p => p.Status == StatusPneu.EmEstoque)
                .ToListAsync();
        }

        public void Update(Pneu pneu) {
            _context.Pneus.Update(pneu);
        }

        public void Remove(Pneu pneu) {
            _context.Pneus.Remove(pneu);
        }

        public async Task<bool> SaveChangesAsync() {
            return await _context.SaveChangesAsync() > 0;
        }
    }
}
