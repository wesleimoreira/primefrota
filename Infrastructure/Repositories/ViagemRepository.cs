using Domain.Entities;
using Domain.Enums;
using Domain.Interfaces;
using Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Repositories {
    public class ViagemRepository(AppDbContext context) : IViagemRepository {
        private readonly AppDbContext _context = context;

        public async Task AddAsync(Viagem viagem) {
            await _context.Viagens.AddAsync(viagem);
        }

        public async Task<Viagem?> GetByIdAsync(Guid id) {
            return await _context.Viagens
                .Include(v => v.Veiculo)
                .Include(v => v.Motorista)
                .FirstOrDefaultAsync(v => v.Id == id);
        }

        public async Task<IEnumerable<Viagem>> GetAllAsync() {
            return await _context.Viagens
                .Include(v => v.Veiculo)
                .Include(v => v.Motorista)
                .OrderByDescending(v => v.DataSaida)
                .ToListAsync();
        }

        public async Task<bool> VeiculoTemViagemAtivaAsync(Guid veiculoId) {
            return await _context.Viagens
                .AnyAsync(v => v.VeiculoId == veiculoId && v.Status == StatusViagem.EmAndamento);
        }

        public async Task<IEnumerable<Viagem>> GetByVeiculoIdAsync(Guid veiculoId) {
            return await _context.Viagens
                .Include(v => v.Veiculo)
                .Include(v => v.Motorista)
                .Where(v => v.VeiculoId == veiculoId)
                .OrderByDescending(v => v.DataSaida)
                .ToListAsync();
        }

        public async Task<IEnumerable<Viagem>> GetByMotoristaIdAsync(Guid motoristaId) {
            return await _context.Viagens
                .Include(v => v.Veiculo)
                .Include(v => v.Motorista)
                .Where(v => v.MotoristaId == motoristaId)
                .OrderByDescending(v => v.DataSaida)
                .ToListAsync();
        }

        public void Update(Viagem viagem) {
            _context.Viagens.Update(viagem);
        }

        public void Remove(Viagem viagem) {
            _context.Viagens.Remove(viagem);
        }

        public async Task<bool> SaveChangesAsync() {
            return await _context.SaveChangesAsync() > 0;
        }
    }
}
