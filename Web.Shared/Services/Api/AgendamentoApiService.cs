using System.Net.Http.Json;
using Application.DTOs.Agendamentos;
using Web.Shared.Extensions;
using Web.Shared.Models;

namespace Web.Shared.Services.Api {

    public class AgendamentoApiService : IAgendamentoApiService {
        private readonly HttpClient _httpClient;

        public AgendamentoApiService(HttpClient httpClient) {
            _httpClient = httpClient;
        }

        public async Task<List<AgendamentoResponseDto>> GetAllAsync() {
            var response = await _httpClient.GetAsync("api/agendamentos");
            if (!response.IsSuccessStatusCode) return [];
            return await response.Content.ReadFromJsonAsync<List<AgendamentoResponseDto>>() ?? [];
        }

        public async Task<AgendamentoResponseDto?> GetByIdAsync(Guid id) {
            var response = await _httpClient.GetAsync($"api/agendamentos/{id}");
            if (!response.IsSuccessStatusCode) return null;
            return await response.Content.ReadFromJsonAsync<AgendamentoResponseDto>();
        }

        public async Task<List<AgendamentoResponseDto>> GetVencidosAsync() {
            var response = await _httpClient.GetAsync("api/agendamentos/vencidos");
            if (!response.IsSuccessStatusCode) return [];
            return await response.Content.ReadFromJsonAsync<List<AgendamentoResponseDto>>() ?? [];
        }

        public async Task<ApiResult> CreateAsync(CreateAgendamentoDto dto) {
            try {
                var response = await _httpClient.PostAsJsonAsync("api/agendamentos", dto);
                return await response.ToApiResultAsync();
            }
            catch { return ApiResult.Fail("Erro de conexão."); }
        }

        public async Task<ApiResult> UpdateAsync(Guid id, UpdateAgendamentoDto dto) {
            try {
                var response = await _httpClient.PutAsJsonAsync($"api/agendamentos/{id}", dto);
                return await response.ToApiResultAsync();
            }
            catch { return ApiResult.Fail("Erro de conexão."); }
        }

        public async Task<ApiResult> AtivarAsync(Guid id) {
            try {
                var response = await _httpClient.PostAsync($"api/agendamentos/{id}/ativar", null);
                return await response.ToApiResultAsync();
            }
            catch { return ApiResult.Fail("Erro de conexão."); }
        }

        public async Task<ApiResult> DesativarAsync(Guid id) {
            try {
                var response = await _httpClient.PostAsync($"api/agendamentos/{id}/desativar", null);
                return await response.ToApiResultAsync();
            }
            catch { return ApiResult.Fail("Erro de conexão."); }
        }

        public async Task<ApiResult> RegistrarExecucaoAsync(Guid id, RegistrarExecucaoDto dto) {
            try {
                var response = await _httpClient.PostAsJsonAsync($"api/agendamentos/{id}/registrar-execucao", dto);
                return await response.ToApiResultAsync();
            }
            catch { return ApiResult.Fail("Erro de conexão."); }
        }

        public async Task<ApiResult> DeleteAsync(Guid id) {
            try {
                var response = await _httpClient.DeleteAsync($"api/agendamentos/{id}");
                return await response.ToApiResultAsync();
            }
            catch { return ApiResult.Fail("Erro de conexão."); }
        }
    }
}
