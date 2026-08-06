using System.Net.Http.Json;
using Application.DTOs.Multas;
using Web.Shared.Extensions;
using Web.Shared.Models;

namespace Web.Shared.Services.Api {

    public class MultaApiService(HttpClient httpClient) : IMultaApiService {
        private readonly HttpClient _httpClient = httpClient;

        public async Task<List<MultaResponseDto>> GetAllAsync() {
            HttpResponseMessage response = await _httpClient.GetAsync("api/multas");
            if (!response.IsSuccessStatusCode) return [];
            return await response.Content.ReadFromJsonAsync<List<MultaResponseDto>>() ?? [];
        }

        public async Task<MultaResponseDto?> GetByIdAsync(Guid id) {
            HttpResponseMessage response = await _httpClient.GetAsync($"api/multas/{id}");
            if (!response.IsSuccessStatusCode) return null;
            return await response.Content.ReadFromJsonAsync<MultaResponseDto>();
        }

        public async Task<List<MultaResponseDto>> GetByMotoristaAsync(Guid motoristaId) {
            HttpResponseMessage response = await _httpClient.GetAsync($"api/multas/motorista/{motoristaId}");
            if (!response.IsSuccessStatusCode) return [];
            return await response.Content.ReadFromJsonAsync<List<MultaResponseDto>>() ?? [];
        }

        public async Task<List<MultaResponseDto>> GetByVeiculoAsync(Guid veiculoId) {
            HttpResponseMessage response = await _httpClient.GetAsync($"api/multas/veiculo/{veiculoId}");
            if (!response.IsSuccessStatusCode) return [];
            return await response.Content.ReadFromJsonAsync<List<MultaResponseDto>>() ?? [];
        }

        public async Task<ApiResult> CreateAsync(CreateMultaDto dto) {
            try {
                HttpResponseMessage response = await _httpClient.PostAsJsonAsync("api/multas", dto);
                return await response.ToApiResultAsync();
            }
            catch { return ApiResult.Fail("Erro de conexão."); }
        }

        public async Task<ApiResult> PagarAsync(Guid id) {
            try {
                HttpResponseMessage response = await _httpClient.PostAsync($"api/multas/{id}/pagar", null);
                return await response.ToApiResultAsync();
            }
            catch { return ApiResult.Fail("Erro de conexão."); }
        }

        public async Task<ApiResult> DeleteAsync(Guid id) {
            try {
                HttpResponseMessage response = await _httpClient.DeleteAsync($"api/multas/{id}");
                return await response.ToApiResultAsync();
            }
            catch { return ApiResult.Fail("Erro de conexão."); }
        }
    }
}
