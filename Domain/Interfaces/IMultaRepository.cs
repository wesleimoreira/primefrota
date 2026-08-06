using Domain.Entities;

namespace Domain.Interfaces {
    public interface IMultaRepository {
        Task AddAsync(Multa multa);
        Task<Multa?> GetByIdAsync(Guid id);
        Task<IEnumerable<Multa>> GetAllAsync();
        Task<IEnumerable<Multa>> GetByMotoristaIdAsync(Guid motoristaId);
        Task<IEnumerable<Multa>> GetByVeiculoIdAsync(Guid veiculoId);
        Task<int> GetPontosAcumuladosAsync(Guid motoristaId);
        Task<IEnumerable<Multa>> GetByPeriodoAsync(DateTime dataInicio, DateTime dataFim);
        void Update(Multa multa);
        void Remove(Multa multa);
        Task<bool> SaveChangesAsync();
    }
}
