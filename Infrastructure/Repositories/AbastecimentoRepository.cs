using Domain.Entities;
using Domain.Interfaces;
using Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Repositories {
    public class AbastecimentoRepository(AppDbContext context) : IAbastecimentoRepository {
        private readonly AppDbContext _context = context;

        public async Task AddAsync(Abastecimento abastecimento) {
            await _context.Abastecimentos.AddAsync(abastecimento);
        }

        public async Task<Abastecimento?> GetByIdAsync(Guid id) {
            return await _context.Abastecimentos.FindAsync(id);
        }

        public async Task<IEnumerable<Abastecimento>> GetAllAsync() {
            return await _context.Abastecimentos
                .Include(a => a.Veiculo)
                .Include(a => a.Motorista)
                .OrderByDescending(a => a.Data)
                .ToListAsync();
        }

        public async Task<IEnumerable<Abastecimento>> GetByVeiculoIdAsync(Guid veiculoId) {
            return await _context.Abastecimentos
                .Where(a => a.VeiculoId == veiculoId)
                .OrderByDescending(a => a.Data)
                .ToListAsync();
        }

        public async Task<Abastecimento?> GetUltimoAbastecimentoAsync(Guid veiculoId) {
            return await _context.Abastecimentos
                .Where(a => a.VeiculoId == veiculoId)
                .OrderByDescending(a => a.QuilometragemAtual)
                .ThenByDescending(a => a.Data)
                .FirstOrDefaultAsync();
        }

        public async Task<IEnumerable<Abastecimento>> GetByPeriodoAsync(DateTime dataInicio, DateTime dataFim) {
            return await _context.Abastecimentos
                .Include(a => a.Veiculo)
                .Include(a => a.Motorista)
                .Where(a => a.Data >= dataInicio && a.Data <= dataFim)
                .OrderByDescending(a => a.Data)
                .ToListAsync();
        }

        public void Remove(Abastecimento abastecimento) {
            _context.Abastecimentos.Remove(abastecimento);
        }

        public async Task<bool> SaveChangesAsync() {
            return await _context.SaveChangesAsync() > 0;
        }
    }
}
