using Domain.Enums;

namespace Application.DTOs.Viagens {
    public record ViagemResponseDto(
        Guid Id,
        Guid VeiculoId,
        string VeiculoPlaca,
        Guid MotoristaId,
        string MotoristaNome,
        string Origem,
        string Destino,
        DateTime DataSaida,
        DateTime? DataChegada,
        int KmSaida,
        int? KmChegada,
        string? Observacoes,
        StatusViagem Status,
        int? DistanciaPercorrida,
        DateTime CreatedAt,
        DateTime? UpdatedAt
    );
}
