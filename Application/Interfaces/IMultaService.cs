using Application.DTOs.Multas;

namespace Application.Interfaces {
    public interface IMultaService {
        Task<MultaResponseDto> CreateAsync(CreateMultaDto dto);
        Task<MultaResponseDto?> GetByIdAsync(Guid id);
        Task<IEnumerable<MultaResponseDto>> GetAllAsync();
        Task<IEnumerable<MultaResponseDto>> GetByMotoristaIdAsync(Guid motoristaId);
        Task<IEnumerable<MultaResponseDto>> GetByVeiculoIdAsync(Guid veiculoId);
        Task PagarAsync(Guid id);
        Task DeleteAsync(Guid id);
    }
}
