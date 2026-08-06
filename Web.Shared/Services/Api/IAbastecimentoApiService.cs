using Application.DTOs.Abastecimentos;
using Web.Shared.Models;

namespace Web.Shared.Services.Api {

    public interface IAbastecimentoApiService {
        Task<List<AbastecimentoResponseDto>> GetAllAsync();
        Task<AbastecimentoResponseDto?> GetByIdAsync(Guid id);
        Task<ApiResult> CreateAsync(CreateAbastecimentoDto dto);
        Task<ApiResult> DeleteAsync(Guid id);
    }
}
