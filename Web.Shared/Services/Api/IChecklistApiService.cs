using Application.DTOs.Checklists;
using Web.Shared.Models;

namespace Web.Shared.Services.Api {

    public interface IChecklistApiService {
        Task<List<ChecklistResponseDto>> GetAllAsync();
        Task<ChecklistResponseDto?> GetByIdAsync(Guid id);
        Task<List<ChecklistResponseDto>> GetByVeiculoAsync(Guid veiculoId);
        Task<List<ChecklistResponseDto>> GetByViagemAsync(Guid viagemId);
        Task<ApiResult> CreateAsync(CreateChecklistDto dto);
        Task<ChecklistResponseDto?> MarcarRespostaAsync(Guid checklistId, Guid respostaId, bool conforme);
        Task<ApiResult> FinalizarAsync(Guid id);
        Task<ApiResult> DeleteAsync(Guid id);
    }
}
