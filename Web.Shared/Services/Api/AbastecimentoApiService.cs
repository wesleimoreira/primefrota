using System.Net.Http.Json;
using Application.DTOs.Abastecimentos;
using Web.Shared.Extensions;
using Web.Shared.Models;

namespace Web.Shared.Services.Api {

    public class AbastecimentoApiService : IAbastecimentoApiService {
        private readonly HttpClient _httpClient;

        public AbastecimentoApiService(HttpClient httpClient) {
            _httpClient = httpClient;
        }

        public async Task<List<AbastecimentoResponseDto>> GetAllAsync() {
            var response = await _httpClient.GetAsync("api/abastecimentos");
            if (!response.IsSuccessStatusCode) return [];
            return await response.Content.ReadFromJsonAsync<List<AbastecimentoResponseDto>>() ?? [];
        }

        public async Task<AbastecimentoResponseDto?> GetByIdAsync(Guid id) {
            var response = await _httpClient.GetAsync($"api/abastecimentos/{id}");
            if (!response.IsSuccessStatusCode) return null;
            return await response.Content.ReadFromJsonAsync<AbastecimentoResponseDto>();
        }

        public async Task<ApiResult> CreateAsync(CreateAbastecimentoDto dto) {
            try {
                var response = await _httpClient.PostAsJsonAsync("api/abastecimentos", dto);
                return await response.ToApiResultAsync();
            }
            catch { return ApiResult.Fail("Erro de conexão."); }
        }

        public async Task<ApiResult> DeleteAsync(Guid id) {
            try {
                var response = await _httpClient.DeleteAsync($"api/abastecimentos/{id}");
                return await response.ToApiResultAsync();
            }
            catch { return ApiResult.Fail("Erro de conexão."); }
        }
    }
}
