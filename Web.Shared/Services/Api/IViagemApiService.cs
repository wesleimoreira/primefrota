using Application.DTOs.Viagens;
using Web.Shared.Models;

namespace Web.Shared.Services.Api {

    public interface IViagemApiService {
        Task<List<ViagemResponseDto>> GetAllAsync();
        Task<ViagemResponseDto?> GetByIdAsync(Guid id);
        Task<ApiResult> CreateAsync(CreateViagemDto dto);
        Task<ApiResult> FinalizarAsync(Guid id, FinalizarViagemDto dto);
        Task<ApiResult> CancelarAsync(Guid id);
        Task<ApiResult> DeleteAsync(Guid id);
    }
}
