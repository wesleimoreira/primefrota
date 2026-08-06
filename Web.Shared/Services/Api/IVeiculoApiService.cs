using Application.DTOs.Veiculos;
using Web.Shared.Models;

namespace Web.Shared.Services.Api {

    public interface IVeiculoApiService {
        Task<List<VeiculoResponseDto>> GetAllAsync();
        Task<VeiculoResponseDto?> GetByIdAsync(Guid id);
        Task<ApiResult> CreateAsync(CreateVeiculoDto dto);
        Task<ApiResult> UpdateAsync(Guid id, UpdateVeiculoDto dto);
        Task<ApiResult> AtualizarDocumentosAsync(Guid id, DateTime? vencimentoIPVA, DateTime? vencimentoLicenciamento, DateTime? vencimentoSeguro);
        Task<ApiResult> DeleteAsync(Guid id);
    }
}
