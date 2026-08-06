using Domain.Entities;

namespace Domain.Interfaces {
    public interface IManutencaoRepository {
        Task AddAsync(Manutencao manutencao);
        Task<Manutencao?> GetByIdAsync(Guid id);
        Task<IEnumerable<Manutencao>> GetAllAsync();
        Task<IEnumerable<Manutencao>> GetByVeiculoIdAsync(Guid veiculoId);
        Task<bool> VeiculoTemManutencaoAtiva(Guid veiculoId);
        Task<IEnumerable<Manutencao>> GetByPeriodoAsync(DateTime dataInicio, DateTime dataFim);
        void Update(Manutencao manutencao);
        void Remove(Manutencao manutencao);
        Task<bool> SaveChangesAsync();
    }
}
