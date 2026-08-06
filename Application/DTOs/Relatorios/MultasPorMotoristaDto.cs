namespace Application.DTOs.Relatorios {
    public record MultasPorMotoristaDto(
        Guid MotoristaId,
        string Nome,
        int Quantidade,
        int TotalPontos,
        decimal ValorTotal
    );
}
