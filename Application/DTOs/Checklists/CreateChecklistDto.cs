using System.ComponentModel.DataAnnotations;
using Domain.Enums;

namespace Application.DTOs.Checklists {
    public record CreateChecklistRespostaDto(
        [Required(ErrorMessage = "Descrição do item é obrigatória.")]
        [MaxLength(200, ErrorMessage = "Descrição deve ter no máximo 200 caracteres.")]
        string Descricao,

        bool Conforme = false,

        [MaxLength(500, ErrorMessage = "Observação deve ter no máximo 500 caracteres.")]
        string? Observacao = null
    );

    public record CreateChecklistDto(
        [Required(ErrorMessage = "Veículo é obrigatório.")]
        Guid VeiculoId,

        [Required(ErrorMessage = "Motorista é obrigatório.")]
        Guid MotoristaId,

        Guid? ViagemId,

        [Required(ErrorMessage = "Tipo de checklist é obrigatório.")]
        TipoChecklist Tipo,

        [Required(ErrorMessage = "Data de inspeção é obrigatória.")]
        DateTime DataInspecao,

        [MaxLength(500, ErrorMessage = "Observações deve ter no máximo 500 caracteres.")]
        string? Observacoes,

        [Required(ErrorMessage = "Respostas são obrigatórias.")]
        [MinLength(1, ErrorMessage = "Deve haver pelo menos uma resposta.")]
        List<CreateChecklistRespostaDto> Respostas
    );
}
