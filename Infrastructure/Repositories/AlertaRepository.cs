using Domain.Entities;
using Domain.Enums;
using Domain.Interfaces;
using Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Repositories {
    public class AlertaRepository(AppDbContext context) : IAlertaRepository {
        private readonly AppDbContext _context = context;

        public async Task AddAsync(Alerta alerta) {
            await _context.Alertas.AddAsync(alerta);
        }

        public async Task<Alerta?> GetByIdAsync(Guid id) {
            return await _context.Alertas.FindAsync(id);
        }

        public async Task<IEnumerable<Alerta>> GetAllAsync() {
            return await _context.Alertas
                .OrderByDescending(a => a.CreatedAt)
                .ToListAsync();
        }

        public async Task<IEnumerable<Alerta>> GetPendentesAsync() {
            return await _context.Alertas
                .Where(a => !a.Lido)
                .OrderByDescending(a => a.Gravidade)
                .ThenByDescending(a => a.CreatedAt)
                .ToListAsync();
        }

        public async Task<IEnumerable<Alerta>> GetByVeiculoIdAsync(Guid veiculoId) {
            return await _context.Alertas
                .Where(a => a.VeiculoId == veiculoId)
                .OrderByDescending(a => a.CreatedAt)
                .ToListAsync();
        }

        public async Task<IEnumerable<Alerta>> GetByMotoristaIdAsync(Guid motoristaId) {
            return await _context.Alertas
                .Where(a => a.MotoristaId == motoristaId)
                .OrderByDescending(a => a.CreatedAt)
                .ToListAsync();
        }

        public async Task<bool> ExisteAlertaPendenteAsync(TipoAlerta tipo, Guid? veiculoId, Guid? motoristaId) {
            return await _context.Alertas.AnyAsync(a =>
                !a.Lido &&
                a.Tipo == tipo &&
                a.VeiculoId == veiculoId &&
                a.MotoristaId == motoristaId);
        }

        public void Update(Alerta alerta) {
            _context.Alertas.Update(alerta);
        }

        public async Task<bool> SaveChangesAsync() {
            return await _context.SaveChangesAsync() > 0;
        }
    }
}
