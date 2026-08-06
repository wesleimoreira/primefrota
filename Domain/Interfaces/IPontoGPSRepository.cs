using Domain.Entities;

namespace Domain.Interfaces {
    public interface IPontoGPSRepository {
        Task<IEnumerable<PontoGPS>> GetByViagemAsync(Guid viagemId);
        Task<PontoGPS?> GetUltimoPontoVeiculoAsync(Guid veiculoId);
        Task AddAsync(PontoGPS ponto);
        Task AddRangeAsync(IEnumerable<PontoGPS> pontos);
    }
}
