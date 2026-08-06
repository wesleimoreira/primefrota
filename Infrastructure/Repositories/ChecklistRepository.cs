using Domain.Entities;
using Domain.Interfaces;
using Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Repositories {
    public class ChecklistRepository(AppDbContext context) : IChecklistRepository {
        private readonly AppDbContext _context = context;

        public async Task AddAsync(Checklist checklist) {
            await _context.Checklists.AddAsync(checklist);
        }

        public async Task<Checklist?> GetByIdAsync(Guid id) {
            return await _context.Checklists
                .Include(c => c.Respostas)
                .Include(c => c.Veiculo)
                .Include(c => c.Motorista)
                .FirstOrDefaultAsync(c => c.Id == id);
        }

        public async Task<IEnumerable<Checklist>> GetAllAsync() {
            return await _context.Checklists
                .Include(c => c.Respostas)
                .Include(c => c.Veiculo)
                .Include(c => c.Motorista)
                .OrderByDescending(c => c.DataInspecao)
                .ToListAsync();
        }

        public async Task<IEnumerable<Checklist>> GetByVeiculoIdAsync(Guid veiculoId) {
            return await _context.Checklists
                .Include(c => c.Respostas)
                .Include(c => c.Veiculo)
                .Include(c => c.Motorista)
                .Where(c => c.VeiculoId == veiculoId)
                .OrderByDescending(c => c.DataInspecao)
                .ToListAsync();
        }

        public async Task<IEnumerable<Checklist>> GetByViagemIdAsync(Guid viagemId) {
            return await _context.Checklists
                .Include(c => c.Respostas)
                .Include(c => c.Veiculo)
                .Include(c => c.Motorista)
                .Where(c => c.ViagemId == viagemId)
                .OrderByDescending(c => c.DataInspecao)
                .ToListAsync();
        }

        public void Remove(Checklist checklist) {
            _context.Checklists.Remove(checklist);
        }

        public async Task<bool> SaveChangesAsync() {
            return await _context.SaveChangesAsync() > 0;
        }
    }
}
