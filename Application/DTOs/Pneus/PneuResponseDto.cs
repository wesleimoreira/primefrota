using Domain.Enums;

namespace Application.DTOs.Pneus {
    public record PneuResponseDto(
        Guid Id,
        Guid? VeiculoId,
        string? VeiculoPlaca,
        string? Posicao,
        string Marca,
        string Modelo,
        DateTime? DataInstalacao,
        int? KmInstalacao,
        int VidaUtilKm,
        StatusPneu Status,
        decimal PercentualVidaUtil,
        bool AlertaDesgaste,
        DateTime CreatedAt,
        DateTime? UpdatedAt
    );
}
