using Application.DTOs.Score;

namespace Web.Shared.Services.Api {

    public interface IScoreApiService {
        Task<PontuacaoViagemDto?> CalcularScoreAsync(Guid viagemId);
        Task<ScoreMotoristaDto?> GetScoreMotoristaAsync(Guid motoristaId);
        Task<List<RankingMotoristaDto>> GetRankingAsync();
    }
}
