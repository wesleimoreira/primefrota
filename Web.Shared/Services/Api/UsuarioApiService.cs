using System.Net.Http.Json;
using Application.DTOs.Usuarios;
using Web.Shared.Extensions;
using Web.Shared.Models;

namespace Web.Shared.Services.Api {

    public class UsuarioApiService(HttpClient httpClient) : IUsuarioApiService {
        public async Task<List<UsuarioResponseDto>> GetAllAsync() {
            try {
                var response = await httpClient.GetAsync("api/usuarios");
                if (!response.IsSuccessStatusCode) return [];
                return await response.Content.ReadFromJsonAsync<List<UsuarioResponseDto>>() ?? [];
            }
            catch { return []; }
        }

        public async Task<UsuarioResponseDto?> GetByIdAsync(string id) {
            try {
                var response = await httpClient.GetAsync($"api/usuarios/{id}");
                if (!response.IsSuccessStatusCode) return null;
                return await response.Content.ReadFromJsonAsync<UsuarioResponseDto>();
            }
            catch { return null; }
        }

        public async Task<ApiResult> CreateAsync(CreateUsuarioDto dto) {
            try {
                var response = await httpClient.PostAsJsonAsync("api/usuarios", dto);
                return await response.ToApiResultAsync();
            }
            catch { return ApiResult.Fail("Erro de conexão."); }
        }

        public async Task<ApiResult> UpdateAsync(string id, UpdateUsuarioDto dto) {
            try {
                var response = await httpClient.PutAsJsonAsync($"api/usuarios/{id}", dto);
                return await response.ToApiResultAsync();
            }
            catch { return ApiResult.Fail("Erro de conexão."); }
        }

        public async Task<ApiResult> DesativarAsync(string id) {
            try {
                var response = await httpClient.PatchAsync($"api/usuarios/{id}/desativar", null);
                return await response.ToApiResultAsync();
            }
            catch { return ApiResult.Fail("Erro de conexão."); }
        }

        public async Task<ApiResult> AtivarAsync(string id) {
            try {
                var response = await httpClient.PatchAsync($"api/usuarios/{id}/ativar", null);
                return await response.ToApiResultAsync();
            }
            catch { return ApiResult.Fail("Erro de conexão."); }
        }

        public async Task<ApiResult> DeleteAsync(string id) {
            try {
                var response = await httpClient.DeleteAsync($"api/usuarios/{id}");
                return await response.ToApiResultAsync();
            }
            catch { return ApiResult.Fail("Erro de conexão."); }
        }
    }
}
