using Domain.Entities;

namespace Domain.Interfaces {
    public interface IViagemRepository {
        Task AddAsync(Viagem viagem);
        Task<Viagem?> GetByIdAsync(Guid id);
        Task<IEnumerable<Viagem>> GetAllAsync();
        Task<bool> VeiculoTemViagemAtivaAsync(Guid veiculoId);
        Task<IEnumerable<Viagem>> GetByVeiculoIdAsync(Guid veiculoId);
        Task<IEnumerable<Viagem>> GetByMotoristaIdAsync(Guid motoristaId);
        void Update(Viagem viagem);
        void Remove(Viagem viagem);
        Task<bool> SaveChangesAsync();
    }
}
