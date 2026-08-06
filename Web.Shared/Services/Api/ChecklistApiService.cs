using System.Net.Http.Json;
using Application.DTOs.Checklists;
using Web.Shared.Extensions;
using Web.Shared.Models;

namespace Web.Shared.Services.Api {

    public class ChecklistApiService : IChecklistApiService {
        private readonly HttpClient _httpClient;

        public ChecklistApiService(HttpClient httpClient) {
            _httpClient = httpClient;
        }

        public async Task<List<ChecklistResponseDto>> GetAllAsync() {
            try {
                var response = await _httpClient.GetAsync("api/checklists");
                if (!response.IsSuccessStatusCode) return [];
                return await response.Content.ReadFromJsonAsync<List<ChecklistResponseDto>>() ?? [];
            }
            catch { return []; }
        }

        public async Task<ChecklistResponseDto?> GetByIdAsync(Guid id) {
            try {
                var response = await _httpClient.GetAsync($"api/checklists/{id}");
                if (!response.IsSuccessStatusCode) return null;
                return await response.Content.ReadFromJsonAsync<ChecklistResponseDto>();
            }
            catch { return null; }
        }

        public async Task<List<ChecklistResponseDto>> GetByVeiculoAsync(Guid veiculoId) {
            try {
                var response = await _httpClient.GetAsync($"api/checklists/veiculo/{veiculoId}");
                if (!response.IsSuccessStatusCode) return [];
                return await response.Content.ReadFromJsonAsync<List<ChecklistResponseDto>>() ?? [];
            }
            catch { return []; }
        }

        public async Task<List<ChecklistResponseDto>> GetByViagemAsync(Guid viagemId) {
            try {
                var response = await _httpClient.GetAsync($"api/checklists/viagem/{viagemId}");
                if (!response.IsSuccessStatusCode) return [];
                return await response.Content.ReadFromJsonAsync<List<ChecklistResponseDto>>() ?? [];
            }
            catch { return []; }
        }

        public async Task<ApiResult> CreateAsync(CreateChecklistDto dto) {
            try {
                var response = await _httpClient.PostAsJsonAsync("api/checklists", dto);
                return await response.ToApiResultAsync();
            }
            catch { return ApiResult.Fail("Erro de conexão."); }
        }

        public async Task<ChecklistResponseDto?> MarcarRespostaAsync(Guid checklistId, Guid respostaId, bool conforme) {
            try {
                var response = await _httpClient.PatchAsJsonAsync($"api/checklists/{checklistId}/respostas/{respostaId}", conforme);
                if (!response.IsSuccessStatusCode) return null;
                return await response.Content.ReadFromJsonAsync<ChecklistResponseDto>();
            }
            catch { return null; }
        }

        public async Task<ApiResult> FinalizarAsync(Guid id) {
            try {
                var response = await _httpClient.PostAsync($"api/checklists/{id}/finalizar", null);
                return await response.ToApiResultAsync();
            }
            catch { return ApiResult.Fail("Erro de conexão."); }
        }

        public async Task<ApiResult> DeleteAsync(Guid id) {
            try {
                var response = await _httpClient.DeleteAsync($"api/checklists/{id}");
                return await response.ToApiResultAsync();
            }
            catch { return ApiResult.Fail("Erro de conexão."); }
        }
    }
}
