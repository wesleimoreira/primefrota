using System.Net.Http.Json;
using Application.DTOs.Pneus;
using Web.Shared.Extensions;
using Web.Shared.Models;

namespace Web.Shared.Services.Api {

    public class PneuApiService : IPneuApiService {
        private readonly HttpClient _httpClient;

        public PneuApiService(HttpClient httpClient) {
            _httpClient = httpClient;
        }

        public async Task<List<PneuResponseDto>> GetAllAsync() {
            try {
                var response = await _httpClient.GetAsync("api/pneus");
                if (!response.IsSuccessStatusCode) return [];
                return await response.Content.ReadFromJsonAsync<List<PneuResponseDto>>() ?? [];
            }
            catch { return []; }
        }

        public async Task<PneuResponseDto?> GetByIdAsync(Guid id) {
            try {
                var response = await _httpClient.GetAsync($"api/pneus/{id}");
                if (!response.IsSuccessStatusCode) return null;
                return await response.Content.ReadFromJsonAsync<PneuResponseDto>();
            }
            catch { return null; }
        }

        public async Task<List<PneuResponseDto>> GetByVeiculoAsync(Guid veiculoId) {
            try {
                var response = await _httpClient.GetAsync($"api/pneus/veiculo/{veiculoId}");
                if (!response.IsSuccessStatusCode) return [];
                return await response.Content.ReadFromJsonAsync<List<PneuResponseDto>>() ?? [];
            }
            catch { return []; }
        }

        public async Task<List<PneuResponseDto>> GetEstoqueAsync() {
            try {
                var response = await _httpClient.GetAsync("api/pneus/estoque");
                if (!response.IsSuccessStatusCode) return [];
                return await response.Content.ReadFromJsonAsync<List<PneuResponseDto>>() ?? [];
            }
            catch { return []; }
        }

        public async Task<ApiResult> CreateAsync(CreatePneuDto dto) {
            try {
                var response = await _httpClient.PostAsJsonAsync("api/pneus", dto);
                return await response.ToApiResultAsync();
            }
            catch { return ApiResult.Fail("Erro de conexão."); }
        }

        public async Task<ApiResult> InstalarAsync(Guid id, InstalarPneuDto dto) {
            try {
                var response = await _httpClient.PostAsJsonAsync($"api/pneus/{id}/instalar", dto);
                return await response.ToApiResultAsync();
            }
            catch { return ApiResult.Fail("Erro de conexão."); }
        }

        public async Task<ApiResult> RemoverAsync(Guid id) {
            try {
                var response = await _httpClient.PostAsync($"api/pneus/{id}/remover", null);
                return await response.ToApiResultAsync();
            }
            catch { return ApiResult.Fail("Erro de conexão."); }
        }

        public async Task<ApiResult> DescartarAsync(Guid id) {
            try {
                var response = await _httpClient.PostAsync($"api/pneus/{id}/descartar", null);
                return await response.ToApiResultAsync();
            }
            catch { return ApiResult.Fail("Erro de conexão."); }
        }

        public async Task<ApiResult> RodizioAsync(Guid veiculoId, RodizioPneuDto dto) {
            try {
                var response = await _httpClient.PostAsJsonAsync($"api/pneus/veiculo/{veiculoId}/rodizio", dto);
                return await response.ToApiResultAsync();
            }
            catch { return ApiResult.Fail("Erro de conexão."); }
        }

        public async Task<ApiResult> DeleteAsync(Guid id) {
            try {
                var response = await _httpClient.DeleteAsync($"api/pneus/{id}");
                return await response.ToApiResultAsync();
            }
            catch { return ApiResult.Fail("Erro de conexão."); }
        }
    }
}
