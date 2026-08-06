using Domain.Entities;
using Domain.Interfaces;
using Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Repositories {
    public class AgendamentoManutencaoRepository(AppDbContext context) : IAgendamentoManutencaoRepository {
        private readonly AppDbContext _context = context;

        public async Task AddAsync(AgendamentoManutencao agendamento) {
            await _context.AgendamentosManutencao.AddAsync(agendamento);
        }

        public async Task<AgendamentoManutencao?> GetByIdAsync(Guid id) {
            return await _context.AgendamentosManutencao
                .Include(a => a.Veiculo)
                .FirstOrDefaultAsync(a => a.Id == id);
        }

        public async Task<IEnumerable<AgendamentoManutencao>> GetAllAsync() {
            return await _context.AgendamentosManutencao
                .Include(a => a.Veiculo)
                .OrderBy(a => a.Descricao)
                .ToListAsync();
        }

        public async Task<IEnumerable<AgendamentoManutencao>> GetByVeiculoIdAsync(Guid veiculoId) {
            return await _context.AgendamentosManutencao
                .Include(a => a.Veiculo)
                .Where(a => a.VeiculoId == veiculoId)
                .ToListAsync();
        }

        public async Task<IEnumerable<AgendamentoManutencao>> GetAtivosAsync() {
            return await _context.AgendamentosManutencao
                .Include(a => a.Veiculo)
                .Where(a => a.Ativo)
                .ToListAsync();
        }

        public void Update(AgendamentoManutencao agendamento) {
            _context.AgendamentosManutencao.Update(agendamento);
        }

        public void Remove(AgendamentoManutencao agendamento) {
            _context.AgendamentosManutencao.Remove(agendamento);
        }

        public async Task<bool> SaveChangesAsync() {
            return await _context.SaveChangesAsync() > 0;
        }
    }
}
