using Application.DTOs.Alertas;

namespace Application.Interfaces {
    public interface IAlertaService {
        Task<IEnumerable<AlertaResponseDto>> GetPendentesAsync();
        Task<IEnumerable<AlertaResponseDto>> GetAllAsync();
        Task<IEnumerable<AlertaResponseDto>> GetByVeiculoIdAsync(Guid veiculoId);
        Task<IEnumerable<AlertaResponseDto>> GetByMotoristaIdAsync(Guid motoristaId);
        Task MarcarComoLidoAsync(Guid id);
        Task MarcarTodosComoLidosAsync();
    }
}
