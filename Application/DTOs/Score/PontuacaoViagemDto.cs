namespace Application.DTOs.Score {
    public record PontuacaoViagemDto(
        Guid ViagemId,
        Guid MotoristaId,
        double PontuacaoFinal,
        double PontosVelocidade,
        double PontosFreadas,
        double PontosAceleracoes,
        double PontosRota,
        DateTime DataViagem);

    public record ScoreMotoristaDto(
        Guid MotoristaId,
        string NomeMotorista,
        double ScoreMedio,
        int TotalViagens,
        double MelhorScore,
        double PiorScore,
        List<PontuacaoViagemDto> Historico);

    public record RankingMotoristaDto(
        int Posicao,
        Guid MotoristaId,
        string NomeMotorista,
        double ScoreMedio,
        int TotalViagens);
}
