using System.Net.Http.Json;
using Application.DTOs.GPS;
using Web.Shared.Extensions;
using Web.Shared.Models;

namespace Web.Shared.Services.Api {

    public class RastreamentoApiService(HttpClient httpClient) : IRastreamentoApiService {
        public async Task<List<PosicaoVeiculoDto>> GetPosicoesTodosVeiculosAsync() {
            var response = await httpClient.GetAsync("api/rastreamento/veiculos/posicoes");
            if (!response.IsSuccessStatusCode) return [];
            return await response.Content.ReadFromJsonAsync<List<PosicaoVeiculoDto>>() ?? [];
        }

        public async Task<PosicaoVeiculoDto?> GetPosicaoVeiculoAsync(Guid veiculoId) {
            var response = await httpClient.GetAsync($"api/rastreamento/veiculo/{veiculoId}/posicao");
            if (!response.IsSuccessStatusCode) return null;
            return await response.Content.ReadFromJsonAsync<PosicaoVeiculoDto>();
        }

        public async Task<RotaViagemDto?> GetRotaViagemAsync(Guid viagemId) {
            var response = await httpClient.GetAsync($"api/rastreamento/viagem/{viagemId}/rota");
            if (!response.IsSuccessStatusCode) return null;
            return await response.Content.ReadFromJsonAsync<RotaViagemDto>();
        }

        public async Task<ApiResult> RegistrarPontoAsync(Guid viagemId, RegistrarPontoGPSDto dto) {
            try {
                var response = await httpClient.PostAsJsonAsync($"api/rastreamento/viagem/{viagemId}/ponto", dto);
                return await response.ToApiResultAsync();
            }
            catch { return ApiResult.Fail("Erro de conexão."); }
        }

        public async Task<ApiResult> RegistrarPontosEmLoteAsync(Guid viagemId, IEnumerable<RegistrarPontoGPSDto> pontos) {
            try {
                var response = await httpClient.PostAsJsonAsync($"api/rastreamento/viagem/{viagemId}/pontos", pontos);
                return await response.ToApiResultAsync();
            }
            catch { return ApiResult.Fail("Erro de conexão."); }
        }
    }
}
