using System.Net.Http.Json;
using Application.DTOs.Custos;

namespace Web.Shared.Services.Api {

    public class CustoApiService : ICustoApiService {
        private readonly HttpClient _httpClient;

        public CustoApiService(HttpClient httpClient) {
            _httpClient = httpClient;
        }

        public async Task<CustoFrotaDto?> GetCustoFrotaAsync(DateTime dataInicio, DateTime dataFim) {
            var response = await _httpClient.GetAsync(
                $"api/custos/frota?dataInicio={dataInicio:yyyy-MM-dd}&dataFim={dataFim:yyyy-MM-dd}");
            if (!response.IsSuccessStatusCode) return null;
            return await response.Content.ReadFromJsonAsync<CustoFrotaDto>();
        }

        public async Task<CustoVeiculoDetalhadoDto?> GetCustoVeiculoAsync(Guid veiculoId, DateTime dataInicio, DateTime dataFim) {
            var response = await _httpClient.GetAsync(
                $"api/custos/veiculo/{veiculoId}?dataInicio={dataInicio:yyyy-MM-dd}&dataFim={dataFim:yyyy-MM-dd}");
            if (!response.IsSuccessStatusCode) return null;
            return await response.Content.ReadFromJsonAsync<CustoVeiculoDetalhadoDto>();
        }

        public async Task<CustoComparativoDto?> GetComparativoAsync(DateTime dataInicio, DateTime dataFim) {
            var response = await _httpClient.GetAsync(
                $"api/custos/comparativo?dataInicio={dataInicio:yyyy-MM-dd}&dataFim={dataFim:yyyy-MM-dd}");
            if (!response.IsSuccessStatusCode) return null;
            return await response.Content.ReadFromJsonAsync<CustoComparativoDto>();
        }

        public async Task<CustoHistoricoDto?> GetHistoricoAsync(int meses = 6) {
            var response = await _httpClient.GetAsync($"api/custos/historico?meses={meses}");
            if (!response.IsSuccessStatusCode) return null;
            return await response.Content.ReadFromJsonAsync<CustoHistoricoDto>();
        }
    }
}
