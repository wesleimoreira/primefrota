using Domain.Entities;

namespace Domain.Interfaces {
    public interface IAbastecimentoRepository {
        Task AddAsync(Abastecimento abastecimento);
        Task<Abastecimento?> GetByIdAsync(Guid id);
        Task<IEnumerable<Abastecimento>> GetAllAsync();
        Task<IEnumerable<Abastecimento>> GetByVeiculoIdAsync(Guid veiculoId);
        Task<Abastecimento?> GetUltimoAbastecimentoAsync(Guid veiculoId);
        Task<IEnumerable<Abastecimento>> GetByPeriodoAsync(DateTime dataInicio, DateTime dataFim);
        void Remove(Abastecimento abastecimento);
        Task<bool> SaveChangesAsync();
    }
}
