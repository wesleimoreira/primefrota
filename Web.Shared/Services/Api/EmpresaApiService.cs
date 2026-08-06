using System.Net.Http.Json;
using Application.DTOs.Admin;
using Application.DTOs.Empresas;
using Application.DTOs.Pagamentos;
using Web.Shared.Extensions;
using Web.Shared.Models;

namespace Web.Shared.Services.Api {

    public class EmpresaApiService(HttpClient httpClient) : IEmpresaApiService {
        public async Task<ApiResult> RegistrarAsync(CadastrarEmpresaDto dto) {
            try {
                var response = await httpClient.PostAsJsonAsync("api/empresas/registrar", dto);
                return await response.ToApiResultAsync();
            }
            catch { return ApiResult.Fail("Erro de conexão."); }
        }

        public async Task<EmpresaResponseDto?> GetMinhaEmpresaAsync() {
            try {
                var response = await httpClient.GetAsync("api/empresas/minha");
                if (!response.IsSuccessStatusCode) return null;
                return await response.Content.ReadFromJsonAsync<EmpresaResponseDto>();
            }
            catch { return null; }
        }

        public async Task<ApiResult> AtualizarPerfilAsync(AtualizarPerfilEmpresaDto dto) {
            try {
                var response = await httpClient.PutAsJsonAsync("api/empresas/minha/perfil", dto);
                return await response.ToApiResultAsync();
            }
            catch { return ApiResult.Fail("Erro de conexão."); }
        }

        public async Task<ApiResult> AlterarMeuPlanoAsync(AlterarPlanoClienteDto dto) {
            try {
                var response = await httpClient.PutAsJsonAsync("api/empresas/minha/plano", dto);
                return await response.ToApiResultAsync();
            }
            catch { return ApiResult.Fail("Erro de conexão."); }
        }

        public async Task<string?> UploadLogoAsync(Stream stream, string fileName, string contentType, long size) {
            try {
                // BrowserFileStream (MAUI/Blazor) não suporta seek nem leitura dupla.
                // Copia para MemoryStream antes de montar o multipart para que o
                // HttpClient possa calcular Content-Length sem tentar rebobinar.
                using var buffer = new MemoryStream((int)size);
                await stream.CopyToAsync(buffer);
                buffer.Position = 0;

                using var content = new MultipartFormDataContent();
                var streamContent = new StreamContent(buffer);
                streamContent.Headers.ContentType = new System.Net.Http.Headers.MediaTypeHeaderValue(contentType);
                content.Add(streamContent, "arquivo", fileName);

                var response = await httpClient.PostAsync("api/empresas/minha/logo", content);
                if (!response.IsSuccessStatusCode) return null;

                var result = await response.Content.ReadFromJsonAsync<LogoUploadResponse>();
                return result?.LogoUrl;
            }
            catch { return null; }
        }

        private record LogoUploadResponse(string LogoUrl);

        public async Task<List<PagamentoResponseDto>> GetPagamentosAsync() {
            try {
                var response = await httpClient.GetAsync("api/empresas/minha/pagamentos");
                if (!response.IsSuccessStatusCode) return [];
                return await response.Content.ReadFromJsonAsync<List<PagamentoResponseDto>>() ?? [];
            }
            catch { return []; }
        }

        public async Task<PixResponseDto?> GerarPixAsync(decimal valor, string descricao) {
            try {
                var dto = new PixRequestDto(valor, descricao);
                var response = await httpClient.PostAsJsonAsync("api/empresas/minha/pix", dto);
                if (!response.IsSuccessStatusCode) return null;
                return await response.Content.ReadFromJsonAsync<PixResponseDto>();
            }
            catch { return null; }
        }

        public async Task<PixResponseDto?> GerarPixPublicoAsync(decimal valor, string descricao) {
            try {
                var dto = new PixRequestDto(valor, descricao);
                var response = await httpClient.PostAsJsonAsync("api/empresas/pix-publico", dto);
                if (!response.IsSuccessStatusCode) return null;
                return await response.Content.ReadFromJsonAsync<PixResponseDto>();
            }
            catch { return null; }
        }
    }
}
