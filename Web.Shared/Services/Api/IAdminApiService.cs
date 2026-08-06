using Application.DTOs.Admin;

namespace Web.Shared.Services.Api {
    public interface IAdminApiService {
        Task<List<EmpresaAdminDto>> GetAllEmpresasAsync();
        Task<EmpresaAdminDto?> GetEmpresaAsync(Guid id);
        Task<bool> AlterarPlanoAsync(Guid id, AlterarPlanoAdminDto dto);
        Task<bool> DefinirLimitesAsync(Guid id, DefinirLimitesExtrasDto dto);
        Task<bool> ReativarAsync(Guid id);
        Task<bool> SuspenderAsync(Guid id);
        Task<bool> CancelarAsync(Guid id);
        Task<PixResponseDto?> GerarPixAsync(decimal valor, string descricao);
    }
}
