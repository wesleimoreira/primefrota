using Application.DTOs.Pneus;

namespace Application.Interfaces {
    public interface IPneuService {
        Task<PneuResponseDto> CreateAsync(CreatePneuDto dto);
        Task<PneuResponseDto?> GetByIdAsync(Guid id);
        Task<IEnumerable<PneuResponseDto>> GetAllAsync();
        Task<IEnumerable<PneuResponseDto>> GetByVeiculoIdAsync(Guid veiculoId);
        Task<IEnumerable<PneuResponseDto>> GetEmEstoqueAsync();
        Task InstalarAsync(Guid id, InstalarPneuDto dto);
        Task RemoverAsync(Guid id);
        Task DescartarAsync(Guid id);
        Task RodizioAsync(Guid veiculoId, RodizioPneuDto dto);
        Task DeleteAsync(Guid id);
    }
}
