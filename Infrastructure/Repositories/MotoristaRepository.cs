using Domain.Entities;
using Domain.Interfaces;
using Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Repositories {
    public class MotoristaRepository(AppDbContext context) : IMotoristaRepository {
        private readonly AppDbContext _context = context;

        public async Task AddAsync(Motorista motorista) {
            await _context.Motoristas.AddAsync(motorista);
        }

        public async Task<Motorista?> GetByIdAsync(Guid id) {
            return await _context.Motoristas.FindAsync(id);
        }

        public async Task<Motorista?> GetByCNHAsync(string cnh) {
            return await _context.Motoristas.FirstOrDefaultAsync(m => m.CNH == cnh);
        }

        public async Task<Motorista?> GetByEmailAsync(string email) {
            string emailNormalizado = email.Trim().ToLowerInvariant();
            return await _context.Motoristas.FirstOrDefaultAsync(m => (string)(object)m.Email == emailNormalizado);
        }

        public async Task<IEnumerable<Motorista>> GetAllAsync() {
            return await _context.Motoristas.OrderBy(m => m.Nome).ToListAsync();
        }

        public void Update(Motorista motorista) {
            _context.Motoristas.Update(motorista);
        }

        public async Task<bool> SaveChangesAsync() {
            return await _context.SaveChangesAsync() > 0;
        }
    }
}
