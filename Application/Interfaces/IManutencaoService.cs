using Application.DTOs.Manutencoes;

namespace Application.Interfaces {
    public interface IManutencaoService {
        Task<ManutencaoResponseDto> CreateAsync(CreateManutencaoDto dto);
        Task<ManutencaoResponseDto?> GetByIdAsync(Guid id);
        Task<IEnumerable<ManutencaoResponseDto>> GetAllAsync();
        Task FinalizarAsync(Guid id, DateTime dataSaida, decimal custoFinal);
        Task DeleteAsync(Guid id);
    }
}
