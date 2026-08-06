using Application.DTOs.Admin;

namespace Application.Interfaces {
    public interface IAdminService {
        Task<IEnumerable<EmpresaAdminDto>> GetAllEmpresasAsync();
        Task<EmpresaAdminDto?> GetEmpresaAsync(Guid id);
        Task AlterarPlanoAsync(Guid empresaId, AlterarPlanoAdminDto dto);
        Task DefinirLimitesExtrasAsync(Guid empresaId, DefinirLimitesExtrasDto dto);
        Task ReativarAsync(Guid empresaId);
        Task SuspenderAsync(Guid empresaId);
        Task CancelarAsync(Guid empresaId);
        Task ConfirmarPagamentoAsync(Guid empresaId, Guid pagamentoId);
    }
}
