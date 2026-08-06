using Application.DTOs.Viagens;

namespace Application.Interfaces {
    public interface IViagemService {
        Task<ViagemResponseDto> CreateAsync(CreateViagemDto dto);
        Task<ViagemResponseDto?> GetByIdAsync(Guid id);
        Task<IEnumerable<ViagemResponseDto>> GetAllAsync();
        Task FinalizarAsync(Guid id, FinalizarViagemDto dto);
        Task CancelarAsync(Guid id);
        Task DeleteAsync(Guid id);
    }
}
