using Application.DTOs.Empresas;
using Application.DTOs.Pagamentos;

namespace Application.Interfaces {
    public interface IEmpresaService {
        Task<EmpresaResponseDto> CadastrarAsync(CadastrarEmpresaDto dto);
        Task<EmpresaResponseDto?> GetByIdAsync(Guid id);
        Task<EmpresaResponseDto> GetMinhaEmpresaAsync();
        Task AtualizarPerfilAsync(AtualizarPerfilEmpresaDto dto);
        Task AlterarPlanoClienteAsync(AlterarPlanoClienteDto dto);
        Task<string> UploadLogoAsync(Stream arquivo, string nomeArquivo, long tamanho);
        Task<IEnumerable<PagamentoResponseDto>> GetPagamentosAsync();
    }
}
