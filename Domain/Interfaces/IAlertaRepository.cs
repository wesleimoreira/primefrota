using Domain.Entities;
using Domain.Enums;

namespace Domain.Interfaces {
    public interface IAlertaRepository {
        Task AddAsync(Alerta alerta);
        Task<Alerta?> GetByIdAsync(Guid id);
        Task<IEnumerable<Alerta>> GetAllAsync();
        Task<IEnumerable<Alerta>> GetPendentesAsync();
        Task<IEnumerable<Alerta>> GetByVeiculoIdAsync(Guid veiculoId);
        Task<IEnumerable<Alerta>> GetByMotoristaIdAsync(Guid motoristaId);
        Task<bool> ExisteAlertaPendenteAsync(TipoAlerta tipo, Guid? veiculoId, Guid? motoristaId);
        void Update(Alerta alerta);
        Task<bool> SaveChangesAsync();
    }
}
