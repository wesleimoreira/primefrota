using Application.DTOs.Motoristas;

namespace Application.Interfaces {
    public interface IMotoristaService {
        Task<MotoristaResponseDto> CreateAsync(CreateMotoristaDto dto);
        Task<MotoristaResponseDto?> GetByIdAsync(Guid id);
        Task<IEnumerable<MotoristaResponseDto>> GetAllAsync();
        Task UpdateAsync(Guid id, UpdateMotoristaDto dto);
        Task DesativarAsync(Guid id);
    }
}
