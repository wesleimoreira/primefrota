using Domain.Entities;
using Domain.Interfaces;
using Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Repositories {
    public class VeiculoRepository(AppDbContext context) : IVeiculoRepository {
        private readonly AppDbContext _context = context;

        public async Task AddAsync(Veiculo veiculo) {
            await _context.Veiculos.AddAsync(veiculo);
        }

        public async Task<Veiculo?> GetByIdAsync(Guid id) {
            return await _context.Veiculos.FindAsync(id);
        }

        public async Task<Veiculo?> GetByPlacaAsync(string placa) {
            return await _context.Veiculos
                .FirstOrDefaultAsync(v => (string)(object)v.Placa == placa);
        }

        public async Task<IEnumerable<Veiculo>> GetAllAsync() {
            return await _context.Veiculos.OrderBy(v => v.Marca).ToListAsync();
        }

        public async Task<bool> HasAbastecimentosRecentes(Guid veiculoId, int dias) {
            DateTime dataLimite = DateTime.Now.AddDays(-dias);
            return await _context.Abastecimentos
                .AnyAsync(a => a.VeiculoId == veiculoId && a.Data >= dataLimite);
        }

        public void Update(Veiculo veiculo) {
            _context.Veiculos.Update(veiculo);
        }

        public async Task<bool> SaveChangesAsync() {
            return await _context.SaveChangesAsync() > 0;
        }
    }
}
