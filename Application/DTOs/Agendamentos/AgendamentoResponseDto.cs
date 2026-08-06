using Domain.Enums;

namespace Application.DTOs.Agendamentos {
    public record AgendamentoResponseDto(
        Guid Id,
        Guid VeiculoId,
        string VeiculoPlaca,
        string Descricao,
        TipoManutencao TipoManutencao,
        int? IntervaloKm,
        int? IntervaloDias,
        int? UltimaExecucaoKm,
        DateTime? UltimaExecucaoData,
        bool Ativo,
        int? ProximaExecucaoKm,
        DateTime? ProximaExecucaoData,
        bool Vencido,
        DateTime CreatedAt,
        DateTime? UpdatedAt
    );
}
