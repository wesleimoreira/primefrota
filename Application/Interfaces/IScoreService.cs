using Application.DTOs.Score;

namespace Application.Interfaces {
    public interface IScoreService {
        Task<PontuacaoViagemDto?> CalcularScoreViagemAsync(Guid viagemId);
        Task<ScoreMotoristaDto?> GetScoreMotoristaAsync(Guid motoristaId);
        Task<List<RankingMotoristaDto>> GetRankingAsync();
    }
}
