using Domain.Entities;

namespace Domain.Interfaces {
    public interface IVeiculoRepository {
        Task AddAsync(Veiculo veiculo);
        Task<Veiculo?> GetByIdAsync(Guid id);
        Task<Veiculo?> GetByPlacaAsync(string placa);
        Task<IEnumerable<Veiculo>> GetAllAsync();
        Task<bool> HasAbastecimentosRecentes(Guid veiculoId, int dias);

        void Update(Veiculo veiculo);
        Task<bool> SaveChangesAsync();
    }
}
