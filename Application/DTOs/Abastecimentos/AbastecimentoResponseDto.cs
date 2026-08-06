using Domain.Enums;

namespace Application.DTOs.Abastecimentos {
    public record AbastecimentoResponseDto(
        Guid Id,
        Guid VeiculoId,
        string VeiculoPlaca,
        Guid MotoristaId,
        string MotoristaNome,
        DateTime Data,
        decimal Litros,
        decimal ValorTotal,
        int QuilometragemAtual,
        TipoCombustivel TipoCombustivel,
        decimal PrecoPorLitro,
        decimal? ConsumoMedioKmL,
        DateTime CreatedAt
    );
}
