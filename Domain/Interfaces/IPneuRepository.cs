using Domain.Entities;

namespace Domain.Interfaces {
    public interface IPneuRepository {
        Task AddAsync(Pneu pneu);
        Task<Pneu?> GetByIdAsync(Guid id);
        Task<IEnumerable<Pneu>> GetAllAsync();
        Task<IEnumerable<Pneu>> GetByVeiculoIdAsync(Guid veiculoId);
        Task<IEnumerable<Pneu>> GetEmEstoqueAsync();
        void Update(Pneu pneu);
        void Remove(Pneu pneu);
        Task<bool> SaveChangesAsync();
    }
}
