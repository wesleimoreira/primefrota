using Domain.Entities;

namespace Domain.Interfaces {
    public interface IChecklistRepository {
        Task AddAsync(Checklist checklist);
        Task<Checklist?> GetByIdAsync(Guid id);
        Task<IEnumerable<Checklist>> GetAllAsync();
        Task<IEnumerable<Checklist>> GetByVeiculoIdAsync(Guid veiculoId);
        Task<IEnumerable<Checklist>> GetByViagemIdAsync(Guid viagemId);
        void Remove(Checklist checklist);
        Task<bool> SaveChangesAsync();
    }
}
