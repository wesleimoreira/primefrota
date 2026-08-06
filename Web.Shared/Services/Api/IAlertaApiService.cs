using Application.DTOs.Alertas;
using Web.Shared.Models;

namespace Web.Shared.Services.Api {

    public interface IAlertaApiService {
        Task<List<AlertaResponseDto>> GetPendentesAsync();
        Task<List<AlertaResponseDto>> GetAllAsync();
        Task<List<AlertaResponseDto>> GetByVeiculoAsync(Guid veiculoId);
        Task<List<AlertaResponseDto>> GetByMotoristaAsync(Guid motoristaId);
        Task<ApiResult> MarcarComoLidoAsync(Guid id);
        Task<ApiResult> MarcarTodosComoLidosAsync();
    }
}
