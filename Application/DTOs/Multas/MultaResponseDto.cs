namespace Application.DTOs.Multas {
    public record MultaResponseDto(
        Guid Id,
        Guid VeiculoId,
        string VeiculoPlaca,
        Guid MotoristaId,
        string MotoristaNome,
        DateTime DataOcorrencia,
        string Descricao,
        string Local,
        decimal Valor,
        int Pontos,
        bool Paga,
        DateTime CreatedAt,
        DateTime? UpdatedAt
    );
}
