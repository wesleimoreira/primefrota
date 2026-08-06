using Application.DTOs.Agendamentos;
using Web.Shared.Models;

namespace Web.Shared.Services.Api {

    public interface IAgendamentoApiService {
        Task<List<AgendamentoResponseDto>> GetAllAsync();
        Task<AgendamentoResponseDto?> GetByIdAsync(Guid id);
        Task<List<AgendamentoResponseDto>> GetVencidosAsync();
        Task<ApiResult> CreateAsync(CreateAgendamentoDto dto);
        Task<ApiResult> UpdateAsync(Guid id, UpdateAgendamentoDto dto);
        Task<ApiResult> AtivarAsync(Guid id);
        Task<ApiResult> DesativarAsync(Guid id);
        Task<ApiResult> RegistrarExecucaoAsync(Guid id, RegistrarExecucaoDto dto);
        Task<ApiResult> DeleteAsync(Guid id);
    }
}
