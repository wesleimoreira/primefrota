using System.Net.Http.Json;
using Application.DTOs.Score;

namespace Web.Shared.Services.Api {

    public class ScoreApiService(HttpClient httpClient) : IScoreApiService {
        public async Task<PontuacaoViagemDto?> CalcularScoreAsync(Guid viagemId) {
            var response = await httpClient.PostAsync($"api/score/viagem/{viagemId}/calcular", null);
            if (!response.IsSuccessStatusCode) return null;
            return await response.Content.ReadFromJsonAsync<PontuacaoViagemDto>();
        }

        public async Task<ScoreMotoristaDto?> GetScoreMotoristaAsync(Guid motoristaId) {
            var response = await httpClient.GetAsync($"api/score/motorista/{motoristaId}");
            if (!response.IsSuccessStatusCode) return null;
            return await response.Content.ReadFromJsonAsync<ScoreMotoristaDto>();
        }

        public async Task<List<RankingMotoristaDto>> GetRankingAsync() {
            var response = await httpClient.GetAsync("api/score/ranking");
            if (!response.IsSuccessStatusCode) return [];
            return await response.Content.ReadFromJsonAsync<List<RankingMotoristaDto>>() ?? [];
        }
    }
}
