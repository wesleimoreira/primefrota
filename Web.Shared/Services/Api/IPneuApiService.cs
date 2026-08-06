using Application.DTOs.Pneus;
using Web.Shared.Models;

namespace Web.Shared.Services.Api {

    public interface IPneuApiService {
        Task<List<PneuResponseDto>> GetAllAsync();
        Task<PneuResponseDto?> GetByIdAsync(Guid id);
        Task<List<PneuResponseDto>> GetByVeiculoAsync(Guid veiculoId);
        Task<List<PneuResponseDto>> GetEstoqueAsync();
        Task<ApiResult> CreateAsync(CreatePneuDto dto);
        Task<ApiResult> InstalarAsync(Guid id, InstalarPneuDto dto);
        Task<ApiResult> RemoverAsync(Guid id);
        Task<ApiResult> DescartarAsync(Guid id);
        Task<ApiResult> RodizioAsync(Guid veiculoId, RodizioPneuDto dto);
        Task<ApiResult> DeleteAsync(Guid id);
    }
}
