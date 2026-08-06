using System.Net.Http.Json;
using Application.DTOs.Admin;

namespace Web.Shared.Services.Api {
    public class AdminApiService(HttpClient httpClient) : IAdminApiService {

        public async Task<List<EmpresaAdminDto>> GetAllEmpresasAsync() {
            try {
                return await httpClient.GetFromJsonAsync<List<EmpresaAdminDto>>("api/admin/empresas") ?? [];
            }
            catch { return []; }
        }

        public async Task<EmpresaAdminDto?> GetEmpresaAsync(Guid id) {
            try {
                var response = await httpClient.GetAsync($"api/admin/empresas/{id}");
                if (!response.IsSuccessStatusCode) return null;
                return await response.Content.ReadFromJsonAsync<EmpresaAdminDto>();
            }
            catch { return null; }
        }

        public async Task<bool> AlterarPlanoAsync(Guid id, AlterarPlanoAdminDto dto) {
            try {
                var response = await httpClient.PutAsJsonAsync($"api/admin/empresas/{id}/plano", dto);
                return response.IsSuccessStatusCode;
            }
            catch { return false; }
        }

        public async Task<bool> DefinirLimitesAsync(Guid id, DefinirLimitesExtrasDto dto) {
            try {
                var response = await httpClient.PutAsJsonAsync($"api/admin/empresas/{id}/limites", dto);
                return response.IsSuccessStatusCode;
            }
            catch { return false; }
        }

        public async Task<bool> ReativarAsync(Guid id) {
            try {
                var response = await httpClient.PutAsync($"api/admin/empresas/{id}/reativar", null);
                return response.IsSuccessStatusCode;
            }
            catch { return false; }
        }

        public async Task<bool> SuspenderAsync(Guid id) {
            try {
                var response = await httpClient.PutAsync($"api/admin/empresas/{id}/suspender", null);
                return response.IsSuccessStatusCode;
            }
            catch { return false; }
        }

        public async Task<bool> CancelarAsync(Guid id) {
            try {
                var response = await httpClient.PutAsync($"api/admin/empresas/{id}/cancelar", null);
                return response.IsSuccessStatusCode;
            }
            catch { return false; }
        }

        public async Task<PixResponseDto?> GerarPixAsync(decimal valor, string descricao) {
            try {
                var dto = new PixRequestDto(valor, descricao);
                var response = await httpClient.PostAsJsonAsync("api/admin/pix", dto);
                if (!response.IsSuccessStatusCode) return null;
                return await response.Content.ReadFromJsonAsync<PixResponseDto>();
            }
            catch { return null; }
        }
    }
}
