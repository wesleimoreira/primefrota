using Application.DTOs.Checklists;

namespace Application.Interfaces {
    public interface IChecklistService {
        Task<ChecklistResponseDto> CreateAsync(CreateChecklistDto dto);
        Task<ChecklistResponseDto?> GetByIdAsync(Guid id);
        Task<IEnumerable<ChecklistResponseDto>> GetAllAsync();
        Task<IEnumerable<ChecklistResponseDto>> GetByVeiculoIdAsync(Guid veiculoId);
        Task<IEnumerable<ChecklistResponseDto>> GetByViagemIdAsync(Guid viagemId);
        Task<ChecklistResponseDto> MarcarRespostaAsync(Guid checklistId, Guid respostaId, bool conforme);
        Task<ChecklistResponseDto> FinalizarAsync(Guid id);
        Task DeleteAsync(Guid id);
    }
}
