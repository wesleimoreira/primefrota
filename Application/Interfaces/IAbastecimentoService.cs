using Application.DTOs.Abastecimentos;

namespace Application.Interfaces {
    public interface IAbastecimentoService {
        Task<AbastecimentoResponseDto> CreateAsync(CreateAbastecimentoDto dto);
        Task<AbastecimentoResponseDto?> GetByIdAsync(Guid id);
        Task<IEnumerable<AbastecimentoResponseDto>> GetAllAsync();
        Task DeleteAsync(Guid id);
    }
}
