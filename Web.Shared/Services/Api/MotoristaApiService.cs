using System.Net.Http.Json;
using Application.DTOs.Motoristas;
using Application.DTOs.Multas;
using Application.DTOs.Score;
using Application.DTOs.Viagens;
using Web.Shared.Extensions;
using Web.Shared.Models;

namespace Web.Shared.Services.Api {

    public class MotoristaApiService : IMotoristaApiService {
        private readonly HttpClient _httpClient;

        public MotoristaApiService(HttpClient httpClient) {
            _httpClient = httpClient;
        }

        public async Task<List<MotoristaResponseDto>> GetAllAsync() {
            try {
                var response = await _httpClient.GetAsync("api/motoristas");
                if (!response.IsSuccessStatusCode) return [];
                return await response.Content.ReadFromJsonAsync<List<MotoristaResponseDto>>() ?? [];
            }
            catch { return []; }
        }

        public async Task<MotoristaResponseDto?> GetByIdAsync(Guid id) {
            try {
                var response = await _httpClient.GetAsync($"api/motoristas/{id}");
                if (!response.IsSuccessStatusCode) return null;
                return await response.Content.ReadFromJsonAsync<MotoristaResponseDto>();
            }
            catch { return null; }
        }

        public async Task<ApiResult> CreateAsync(CreateMotoristaDto dto) {
            try {
                var response = await _httpClient.PostAsJsonAsync("api/motoristas", dto);
                return await response.ToApiResultAsync();
            }
            catch { return ApiResult.Fail("Erro de conexão."); }
        }

        public async Task<ApiResult> UpdateAsync(Guid id, UpdateMotoristaDto dto) {
            try {
                var response = await _httpClient.PutAsJsonAsync($"api/motoristas/{id}", dto);
                return await response.ToApiResultAsync();
            }
            catch { return ApiResult.Fail("Erro de conexão."); }
        }

        public async Task<ApiResult> DeleteAsync(Guid id) {
            try {
                var response = await _httpClient.DeleteAsync($"api/motoristas/{id}");
                return await response.ToApiResultAsync();
            }
            catch { return ApiResult.Fail("Erro de conexão."); }
        }

        // ── Painel do Motorista logado ────────────────────────────────────────

        public async Task<MotoristaResponseDto?> GetMeuPerfilAsync() {
            try {
                var response = await _httpClient.GetAsync("api/motoristas/meu-perfil");
                if (!response.IsSuccessStatusCode) return null;
                return await response.Content.ReadFromJsonAsync<MotoristaResponseDto>();
            }
            catch { return null; }
        }

        public async Task<ScoreMotoristaDto?> GetMeuScoreAsync() {
            try {
                var response = await _httpClient.GetAsync("api/motoristas/meu-score");
                if (!response.IsSuccessStatusCode) return null;
                return await response.Content.ReadFromJsonAsync<ScoreMotoristaDto>();
            }
            catch { return null; }
        }

        public async Task<List<ViagemResponseDto>> GetMinhasViagensAsync() {
            try {
                var response = await _httpClient.GetAsync("api/motoristas/minhas-viagens");
                if (!response.IsSuccessStatusCode) return [];
                return await response.Content.ReadFromJsonAsync<List<ViagemResponseDto>>() ?? [];
            }
            catch { return []; }
        }

        public async Task<List<MultaResponseDto>> GetMinhasMultasAsync() {
            try {
                var response = await _httpClient.GetAsync("api/motoristas/minhas-multas");
                if (!response.IsSuccessStatusCode) return [];
                return await response.Content.ReadFromJsonAsync<List<MultaResponseDto>>() ?? [];
            }
            catch { return []; }
        }
    }
}
