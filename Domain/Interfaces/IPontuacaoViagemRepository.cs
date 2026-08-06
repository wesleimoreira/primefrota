using Domain.Entities;

namespace Domain.Interfaces {
    public interface IPontuacaoViagemRepository {
        Task<PontuacaoViagem?> GetByViagemAsync(Guid viagemId);
        Task<IEnumerable<PontuacaoViagem>> GetByMotoristaAsync(Guid motoristaId);
        Task<IEnumerable<PontuacaoViagem>> GetAllAsync();
        Task AddAsync(PontuacaoViagem pontuacao);
    }
}
