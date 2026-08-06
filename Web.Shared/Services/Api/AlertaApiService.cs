using System.Net.Http.Json;
using Application.DTOs.Alertas;
using Web.Shared.Extensions;
using Web.Shared.Models;

namespace Web.Shared.Services.Api {

    public class AlertaApiService : IAlertaApiService {
        private readonly HttpClient _httpClient;

        public AlertaApiService(HttpClient httpClient) {
            _httpClient = httpClient;
        }

        public async Task<List<AlertaResponseDto>> GetPendentesAsync() {
            try {
                var response = await _httpClient.GetAsync("api/alertas");
                if (!response.IsSuccessStatusCode) return [];
                return await response.Content.ReadFromJsonAsync<List<AlertaResponseDto>>() ?? [];
            }
            catch { return []; }
        }

        public async Task<List<AlertaResponseDto>> GetAllAsync() {
            try {
                var response = await _httpClient.GetAsync("api/alertas/todos");
                if (!response.IsSuccessStatusCode) return [];
                return await response.Content.ReadFromJsonAsync<List<AlertaResponseDto>>() ?? [];
            }
            catch { return []; }
        }

        public async Task<List<AlertaResponseDto>> GetByVeiculoAsync(Guid veiculoId) {
            try {
                var response = await _httpClient.GetAsync($"api/alertas/veiculo/{veiculoId}");
                if (!response.IsSuccessStatusCode) return [];
                return await response.Content.ReadFromJsonAsync<List<AlertaResponseDto>>() ?? [];
            }
            catch { return []; }
        }

        public async Task<List<AlertaResponseDto>> GetByMotoristaAsync(Guid motoristaId) {
            try {
                var response = await _httpClient.GetAsync($"api/alertas/motorista/{motoristaId}");
                if (!response.IsSuccessStatusCode) return [];
                return await response.Content.ReadFromJsonAsync<List<AlertaResponseDto>>() ?? [];
            }
            catch { return []; }
        }

        public async Task<ApiResult> MarcarComoLidoAsync(Guid id) {
            try {
                var response = await _httpClient.PostAsync($"api/alertas/{id}/lido", null);
                return await response.ToApiResultAsync();
            }
            catch { return ApiResult.Fail("Erro de conexão."); }
        }

        public async Task<ApiResult> MarcarTodosComoLidosAsync() {
            try {
                var response = await _httpClient.PostAsync("api/alertas/marcar-todos-lidos", null);
                return await response.ToApiResultAsync();
            }
            catch { return ApiResult.Fail("Erro de conexão."); }
        }
    }
}
