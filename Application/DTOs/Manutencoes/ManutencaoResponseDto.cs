using Domain.Enums;

namespace Application.DTOs.Manutencoes {
    public record ManutencaoResponseDto(
        Guid Id,
        Guid VeiculoId,
        string VeiculoPlaca,
        string Descricao,
        DateTime DataEntrada,
        DateTime? DataSaida,
        decimal CustoEstimado,
        decimal? CustoFinal,
        bool Finalizada,
        TipoManutencao Tipo,
        DateTime CreatedAt,
        DateTime? UpdatedAt
    );
}
