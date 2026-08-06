using Domain.Entities;

namespace Domain.Interfaces {
    public interface IMotoristaRepository {
        Task AddAsync(Motorista motorista);
        Task<Motorista?> GetByIdAsync(Guid id);
        Task<Motorista?> GetByCNHAsync(string cnh);
        Task<Motorista?> GetByEmailAsync(string email);
        Task<IEnumerable<Motorista>> GetAllAsync();
        void Update(Motorista motorista);
        Task<bool> SaveChangesAsync();
    }
}
