using System.Globalization;
using System.Net.Http.Json;
using Application.DTOs.External;

namespace Web.Shared.Services.Api {
    public class FipeApiService(HttpClient httpClient) : IFipeApiService {
        public async Task<List<FipeMarcaDto>> GetMarcasAsync(string tipo = "carros") {
            var response = await httpClient.GetAsync($"api/integracao/fipe/marcas?tipo={tipo}");
            if (!response.IsSuccessStatusCode) return [];
            return await response.Content.ReadFromJsonAsync<List<FipeMarcaDto>>() ?? [];
        }

        public async Task<List<FipeModeloDto>> GetModelosAsync(string tipo, int marcaId) {
            var response = await httpClient.GetAsync($"api/integracao/fipe/marcas/{marcaId}/modelos?tipo={tipo}");
            if (!response.IsSuccessStatusCode) return [];
            return await response.Content.ReadFromJsonAsync<List<FipeModeloDto>>() ?? [];
        }

        public async Task<List<FipeAnoDto>> GetAnosAsync(string tipo, int marcaId, int modeloId) {
            var response = await httpClient.GetAsync($"api/integracao/fipe/marcas/{marcaId}/modelos/{modeloId}/anos?tipo={tipo}");
            if (!response.IsSuccessStatusCode) return [];
            return await response.Content.ReadFromJsonAsync<List<FipeAnoDto>>() ?? [];
        }

        public async Task<FipeResultDto?> GetValorAsync(string tipo, int marcaId, int modeloId, string anoId) {
            var response = await httpClient.GetAsync($"api/integracao/fipe/marcas/{marcaId}/modelos/{modeloId}/anos/{anoId}/valor?tipo={tipo}");
            if (!response.IsSuccessStatusCode) return null;
            return await response.Content.ReadFromJsonAsync<FipeResultDto>();
        }
    }
}
