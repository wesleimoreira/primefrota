using Application.DTOs.Manutencoes;
using Web.Shared.Models;

namespace Web.Shared.Services.Api {

    public interface IManutencaoApiService {
        Task<List<ManutencaoResponseDto>> GetAllAsync();
        Task<ManutencaoResponseDto?> GetByIdAsync(Guid id);
        Task<ApiResult> CreateAsync(CreateManutencaoDto dto);
        Task<ApiResult> FinalizarAsync(Guid id, DateTime dataSaida, decimal custoFinal);
        Task<ApiResult> DeleteAsync(Guid id);
    }
}
