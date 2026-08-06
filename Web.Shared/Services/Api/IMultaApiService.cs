using Application.DTOs.Multas;
using Web.Shared.Models;

namespace Web.Shared.Services.Api {

    public interface IMultaApiService {
        Task<List<MultaResponseDto>> GetAllAsync();
        Task<MultaResponseDto?> GetByIdAsync(Guid id);
        Task<List<MultaResponseDto>> GetByMotoristaAsync(Guid motoristaId);
        Task<List<MultaResponseDto>> GetByVeiculoAsync(Guid veiculoId);
        Task<ApiResult> CreateAsync(CreateMultaDto dto);
        Task<ApiResult> PagarAsync(Guid id);
        Task<ApiResult> DeleteAsync(Guid id);
    }
}
