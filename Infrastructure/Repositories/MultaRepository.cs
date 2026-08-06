using Domain.Entities;
using Domain.Interfaces;
using Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Repositories {
    public class MultaRepository(AppDbContext context) : IMultaRepository {
        private readonly AppDbContext _context = context;

        public async Task AddAsync(Multa multa) {
            await _context.Multas.AddAsync(multa);
        }

        public async Task<Multa?> GetByIdAsync(Guid id) {
            return await _context.Multas
                .Include(m => m.Veiculo)
                .Include(m => m.Motorista)
                .FirstOrDefaultAsync(m => m.Id == id);
        }

        public async Task<IEnumerable<Multa>> GetAllAsync() {
            return await _context.Multas
                .Include(m => m.Veiculo)
                .Include(m => m.Motorista)
                .OrderByDescending(m => m.DataOcorrencia)
                .ToListAsync();
        }

        public async Task<IEnumerable<Multa>> GetByMotoristaIdAsync(Guid motoristaId) {
            return await _context.Multas
                .Include(m => m.Veiculo)
                .Include(m => m.Motorista)
                .Where(m => m.MotoristaId == motoristaId)
                .OrderByDescending(m => m.DataOcorrencia)
                .ToListAsync();
        }

        public async Task<IEnumerable<Multa>> GetByVeiculoIdAsync(Guid veiculoId) {
            return await _context.Multas
                .Include(m => m.Veiculo)
                .Include(m => m.Motorista)
                .Where(m => m.VeiculoId == veiculoId)
                .OrderByDescending(m => m.DataOcorrencia)
                .ToListAsync();
        }

        public async Task<int> GetPontosAcumuladosAsync(Guid motoristaId) {
            return await _context.Multas
                .Where(m => m.MotoristaId == motoristaId && !m.Paga)
                .SumAsync(m => m.Pontos);
        }

        public async Task<IEnumerable<Multa>> GetByPeriodoAsync(DateTime dataInicio, DateTime dataFim) {
            return await _context.Multas
                .Include(m => m.Veiculo)
                .Include(m => m.Motorista)
                .Where(m => m.DataOcorrencia >= dataInicio && m.DataOcorrencia <= dataFim)
                .OrderByDescending(m => m.DataOcorrencia)
                .ToListAsync();
        }

        public void Update(Multa multa) {
            _context.Multas.Update(multa);
        }

        public void Remove(Multa multa) {
            _context.Multas.Remove(multa);
        }

        public async Task<bool> SaveChangesAsync() {
            return await _context.SaveChangesAsync() > 0;
        }
    }
}
