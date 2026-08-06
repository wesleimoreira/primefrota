using System.Net.Http.Json;
using Application.DTOs.Manutencoes;
using Web.Shared.Extensions;
using Web.Shared.Models;

namespace Web.Shared.Services.Api {

    public class ManutencaoApiService(HttpClient httpClient) : IManutencaoApiService {

        private readonly HttpClient _httpClient = httpClient;

        public async Task<List<ManutencaoResponseDto>> GetAllAsync() {
            try {
                HttpResponseMessage response = await _httpClient.GetAsync("api/manutencoes");
                if (!response.IsSuccessStatusCode) return [];
                return await response.Content.ReadFromJsonAsync<List<ManutencaoResponseDto>>() ?? [];
            }
            catch { return []; }
        }

        public async Task<ManutencaoResponseDto?> GetByIdAsync(Guid id) {
            try {
                HttpResponseMessage response = await _httpClient.GetAsync($"api/manutencoes/{id}");
                if (!response.IsSuccessStatusCode) return null;
                return await response.Content.ReadFromJsonAsync<ManutencaoResponseDto>();
            }
            catch {
                return null;
            }
        }

        public async Task<ApiResult> CreateAsync(CreateManutencaoDto dto) {
            try {
                HttpResponseMessage response = await _httpClient.PostAsJsonAsync("api/manutencoes", dto);
                return await response.ToApiResultAsync();
            }
            catch {
                return ApiResult.Fail("Erro de conexão.");
            }
        }

        public async Task<ApiResult> FinalizarAsync(Guid id, DateTime dataSaida, decimal custoFinal) {
            try {
                HttpResponseMessage response = await _httpClient.PostAsJsonAsync($"api/manutencoes/{id}/finalizar", new { DataSaida = dataSaida, CustoFinal = custoFinal });
                return await response.ToApiResultAsync();
            }
            catch { return ApiResult.Fail("Erro de conexão."); }
        }

        public async Task<ApiResult> DeleteAsync(Guid id) {
            try {
                HttpResponseMessage response = await _httpClient.DeleteAsync($"api/manutencoes/{id}");
                return await response.ToApiResultAsync();
            }
            catch { return ApiResult.Fail("Erro de conexão."); }
        }
    }
}
