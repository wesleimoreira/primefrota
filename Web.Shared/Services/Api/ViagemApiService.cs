using System.Net.Http.Json;
using Application.DTOs.Viagens;
using Web.Shared.Extensions;
using Web.Shared.Models;

namespace Web.Shared.Services.Api {

    public class ViagemApiService : IViagemApiService {
        private readonly HttpClient _httpClient;

        public ViagemApiService(HttpClient httpClient) {
            _httpClient = httpClient;
        }

        public async Task<List<ViagemResponseDto>> GetAllAsync() {
            try {
                var response = await _httpClient.GetAsync("api/viagens");
                if (!response.IsSuccessStatusCode) return [];
                return await response.Content.ReadFromJsonAsync<List<ViagemResponseDto>>() ?? [];
            }
            catch { return []; }
        }

        public async Task<ViagemResponseDto?> GetByIdAsync(Guid id) {
            try {
                var response = await _httpClient.GetAsync($"api/viagens/{id}");
                if (!response.IsSuccessStatusCode) return null;
                return await response.Content.ReadFromJsonAsync<ViagemResponseDto>();
            }
            catch { return null; }
        }

        public async Task<ApiResult> CreateAsync(CreateViagemDto dto) {
            try {
                var response = await _httpClient.PostAsJsonAsync("api/viagens", dto);
                return await response.ToApiResultAsync();
            }
            catch { return ApiResult.Fail("Erro de conexão."); }
        }

        public async Task<ApiResult> FinalizarAsync(Guid id, FinalizarViagemDto dto) {
            try {
                var response = await _httpClient.PostAsJsonAsync($"api/viagens/{id}/finalizar", dto);
                return await response.ToApiResultAsync();
            }
            catch { return ApiResult.Fail("Erro de conexão."); }
        }

        public async Task<ApiResult> CancelarAsync(Guid id) {
            try {
                var response = await _httpClient.PostAsync($"api/viagens/{id}/cancelar", null);
                return await response.ToApiResultAsync();
            }
            catch { return ApiResult.Fail("Erro de conexão."); }
        }

        public async Task<ApiResult> DeleteAsync(Guid id) {
            try {
                var response = await _httpClient.DeleteAsync($"api/viagens/{id}");
                return await response.ToApiResultAsync();
            }
            catch { return ApiResult.Fail("Erro de conexão."); }
        }
    }
}
