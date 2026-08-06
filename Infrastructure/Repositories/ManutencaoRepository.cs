using Domain.Entities;
using Domain.Interfaces;
using Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Repositories {
    public class ManutencaoRepository(AppDbContext context) : IManutencaoRepository {
        private readonly AppDbContext _context = context;

        public async Task AddAsync(Manutencao manutencao) {
            await _context.Manutencoes.AddAsync(manutencao);
        }

        public async Task<Manutencao?> GetByIdAsync(Guid id) {
            return await _context.Manutencoes.FindAsync(id);
        }

        public async Task<IEnumerable<Manutencao>> GetAllAsync() {
            return await _context.Manutencoes
                .Include(m => m.Veiculo)
                .OrderByDescending(m => m.DataEntrada)
                .ToListAsync();
        }

        public async Task<IEnumerable<Manutencao>> GetByVeiculoIdAsync(Guid veiculoId) {
            return await _context.Manutencoes
                .Where(m => m.VeiculoId == veiculoId)
                .OrderByDescending(m => m.DataEntrada)
                .ToListAsync();
        }

        public async Task<bool> VeiculoTemManutencaoAtiva(Guid veiculoId) {
            return await _context.Manutencoes
                .AnyAsync(m => m.VeiculoId == veiculoId && m.DataSaida == null);
        }

        public async Task<IEnumerable<Manutencao>> GetByPeriodoAsync(DateTime dataInicio, DateTime dataFim) {
            return await _context.Manutencoes
                .Include(m => m.Veiculo)
                .Where(m => m.DataEntrada >= dataInicio && m.DataEntrada <= dataFim)
                .OrderByDescending(m => m.DataEntrada)
                .ToListAsync();
        }

        public void Update(Manutencao manutencao) {
            _context.Manutencoes.Update(manutencao);
        }

        public void Remove(Manutencao manutencao) {
            _context.Manutencoes.Remove(manutencao);
        }

        public async Task<bool> SaveChangesAsync() {
            return await _context.SaveChangesAsync() > 0;
        }
    }
}
