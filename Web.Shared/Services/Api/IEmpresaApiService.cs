using Application.DTOs.Admin;
using Application.DTOs.Empresas;
using Application.DTOs.Pagamentos;
using Web.Shared.Models;

namespace Web.Shared.Services.Api {

    public interface IEmpresaApiService {
        Task<ApiResult> RegistrarAsync(CadastrarEmpresaDto dto);
        Task<EmpresaResponseDto?> GetMinhaEmpresaAsync();
        Task<ApiResult> AtualizarPerfilAsync(AtualizarPerfilEmpresaDto dto);
        Task<ApiResult> AlterarMeuPlanoAsync(AlterarPlanoClienteDto dto);
        Task<string?> UploadLogoAsync(Stream stream, string fileName, string contentType, long size);
        Task<List<PagamentoResponseDto>> GetPagamentosAsync();
        Task<PixResponseDto?> GerarPixAsync(decimal valor, string descricao);
        Task<PixResponseDto?> GerarPixPublicoAsync(decimal valor, string descricao);
    }
}
