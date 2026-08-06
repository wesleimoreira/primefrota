using Domain.Enums;

namespace Application.DTOs.Checklists {
    public record ChecklistRespostaResponseDto(
        Guid Id,
        string Descricao,
        bool Conforme,
        string? Observacao
    );

    public record ChecklistResponseDto(
        Guid Id,
        Guid VeiculoId,
        string VeiculoPlaca,
        Guid MotoristaId,
        string MotoristaNome,
        Guid? ViagemId,
        TipoChecklist Tipo,
        StatusChecklist Status,
        DateTime DataInspecao,
        string? Observacoes,
        bool TodosConformes,
        int TotalItens,
        int ItensConformes,
        List<ChecklistRespostaResponseDto> Respostas,
        DateTime CreatedAt,
        DateTime? UpdatedAt
    );
}
