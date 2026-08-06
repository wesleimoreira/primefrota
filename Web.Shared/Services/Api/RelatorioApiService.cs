using System.Net.Http.Json;
using Application.DTOs.Custos;
using Application.DTOs.Relatorios;

namespace Web.Shared.Services.Api {

    public class RelatorioApiService : IRelatorioApiService {
        private readonly HttpClient _httpClient;

        public RelatorioApiService(HttpClient httpClient) {
            _httpClient = httpClient;
        }

        public async Task<ResumoFrotaDto?> GetResumoFrotaAsync() {
            try {
                var response = await _httpClient.GetAsync("api/relatorios/resumo-frota");
                if (!response.IsSuccessStatusCode) return null;
                return await response.Content.ReadFromJsonAsync<ResumoFrotaDto>();
            }
            catch { return null; }
        }

        public async Task<CustoFrotaDto?> GetCustoFrotaMesAtualAsync() {
            try {
                var hoje = DateTime.Today;
                var inicio = new DateTime(hoje.Year, hoje.Month, 1);
                var fim = inicio.AddMonths(1).AddDays(-1);
                var response = await _httpClient.GetAsync(
                    $"api/custos/frota?dataInicio={inicio:yyyy-MM-dd}&dataFim={fim:yyyy-MM-dd}");
                if (!response.IsSuccessStatusCode) return null;
                return await response.Content.ReadFromJsonAsync<CustoFrotaDto>();
            }
            catch { return null; }
        }

        public async Task<List<DocumentoVencendoDto>> GetDocumentosVencendoAsync() {
            try {
                var response = await _httpClient.GetAsync("api/relatorios/documentos-vencendo");
                if (!response.IsSuccessStatusCode) return [];
                return await response.Content.ReadFromJsonAsync<List<DocumentoVencendoDto>>() ?? [];
            }
            catch { return []; }
        }

        public async Task<List<ConsumoMedioDto>> GetConsumoMedioAsync() {
            try {
                var response = await _httpClient.GetAsync("api/relatorios/consumo-medio");
                if (!response.IsSuccessStatusCode) return [];
                return await response.Content.ReadFromJsonAsync<List<ConsumoMedioDto>>() ?? [];
            }
            catch { return []; }
        }

        public async Task<List<CustoPorVeiculoDto>> GetCustosPorVeiculoAsync(DateTime dataInicio, DateTime dataFim) {
            try {
                var response = await _httpClient.GetAsync(
                    $"api/relatorios/custos-por-veiculo?dataInicio={dataInicio:yyyy-MM-dd}&dataFim={dataFim:yyyy-MM-dd}");
                if (!response.IsSuccessStatusCode) return [];
                return await response.Content.ReadFromJsonAsync<List<CustoPorVeiculoDto>>() ?? [];
            }
            catch { return []; }
        }
    }
}
