using System.Net.Http.Json;
using Application.DTOs.Veiculos;
using Web.Shared.Extensions;
using Web.Shared.Models;

namespace Web.Shared.Services.Api {

    public class VeiculoApiService(HttpClient httpClient) : IVeiculoApiService {
        private readonly HttpClient _httpClient = httpClient;

        public async Task<List<VeiculoResponseDto>> GetAllAsync() {
            try {
                HttpResponseMessage response = await _httpClient.GetAsync("api/veiculos");
                if (!response.IsSuccessStatusCode) return [];
                return await response.Content.ReadFromJsonAsync<List<VeiculoResponseDto>>() ?? [];
            }
            catch { return []; }
        }

        public async Task<VeiculoResponseDto?> GetByIdAsync(Guid id) {
            try {
                HttpResponseMessage response = await _httpClient.GetAsync($"api/veiculos/{id}");
                if (!response.IsSuccessStatusCode) return null;
                return await response.Content.ReadFromJsonAsync<VeiculoResponseDto>();
            }
            catch { return null; }
        }

        public async Task<ApiResult> CreateAsync(CreateVeiculoDto dto) {
            try {
                HttpResponseMessage response = await _httpClient.PostAsJsonAsync("api/veiculos", dto);
                return await response.ToApiResultAsync();
            }
            catch { return ApiResult.Fail("Erro de conexão."); }
        }

        public async Task<ApiResult> UpdateAsync(Guid id, UpdateVeiculoDto dto) {
            try {
                HttpResponseMessage response = await _httpClient.PutAsJsonAsync($"api/veiculos/{id}", dto);
                return await response.ToApiResultAsync();
            }
            catch { return ApiResult.Fail("Erro de conexão."); }
        }

        public async Task<ApiResult> AtualizarDocumentosAsync(Guid id, DateTime? vencimentoIPVA, DateTime? vencimentoLicenciamento, DateTime? vencimentoSeguro) {
            try {
                HttpResponseMessage response = await _httpClient.PutAsJsonAsync($"api/veiculos/{id}/documentos", new {
                    VencimentoIPVA = vencimentoIPVA,
                    VencimentoLicenciamento = vencimentoLicenciamento,
                    VencimentoSeguro = vencimentoSeguro
                });
                return await response.ToApiResultAsync();
            }
            catch { return ApiResult.Fail("Erro de conexão."); }
        }

        public async Task<ApiResult> DeleteAsync(Guid id) {
            try {
                HttpResponseMessage response = await _httpClient.DeleteAsync($"api/veiculos/{id}");
                return await response.ToApiResultAsync();
            }
            catch { return ApiResult.Fail("Erro de conexão."); }
        }
    }
}
