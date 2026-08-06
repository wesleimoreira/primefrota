using Application.DTOs.Agendamentos;

namespace Application.Interfaces {
    public interface IAgendamentoManutencaoService {
        Task<AgendamentoResponseDto> CreateAsync(CreateAgendamentoDto dto);
        Task<AgendamentoResponseDto?> GetByIdAsync(Guid id);
        Task<IEnumerable<AgendamentoResponseDto>> GetAllAsync();
        Task<IEnumerable<AgendamentoResponseDto>> GetVencidosAsync();
        Task UpdateAsync(Guid id, UpdateAgendamentoDto dto);
        Task AtivarAsync(Guid id);
        Task DesativarAsync(Guid id);
        Task RegistrarExecucaoAsync(Guid id, RegistrarExecucaoDto dto);
        Task DeleteAsync(Guid id);
    }
}
