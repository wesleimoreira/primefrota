using Domain.Entities;

namespace Domain.Interfaces {
    public interface IAgendamentoManutencaoRepository {
        Task AddAsync(AgendamentoManutencao agendamento);
        Task<AgendamentoManutencao?> GetByIdAsync(Guid id);
        Task<IEnumerable<AgendamentoManutencao>> GetAllAsync();
        Task<IEnumerable<AgendamentoManutencao>> GetByVeiculoIdAsync(Guid veiculoId);
        Task<IEnumerable<AgendamentoManutencao>> GetAtivosAsync();
        void Update(AgendamentoManutencao agendamento);
        void Remove(AgendamentoManutencao agendamento);
        Task<bool> SaveChangesAsync();
    }
}
