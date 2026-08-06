using Application.DTOs.Veiculos;

namespace Application.Interfaces {
    public interface IVeiculoService {
        Task<VeiculoResponseDto> CreateAsync(CreateVeiculoDto dto);
        Task<VeiculoResponseDto?> GetByIdAsync(Guid id);
        Task<IEnumerable<VeiculoResponseDto>> GetAllAsync();
        Task UpdateAsync(Guid id, UpdateVeiculoDto dto);
        Task DesativarAsync(Guid id);
        Task AtualizarDocumentosAsync(Guid id, DateTime? vencimentoIPVA, DateTime? vencimentoLicenciamento, DateTime? vencimentoSeguro);
    }
}
