using System.ComponentModel.DataAnnotations;
using Domain.Enums;

namespace Application.DTOs.Agendamentos {
    public record CreateAgendamentoDto(
        [Required(ErrorMessage = "Veículo é obrigatório.")]
        Guid VeiculoId,

        [Required(ErrorMessage = "Descrição é obrigatória.")]
        [MaxLength(500, ErrorMessage = "Descrição deve ter no máximo 500 caracteres.")]
        string Descricao,

        [Required(ErrorMessage = "Tipo de manutenção é obrigatório.")]
        TipoManutencao TipoManutencao,

        [Range(1, int.MaxValue, ErrorMessage = "Intervalo de Km deve ser positivo.")]
        int? IntervaloKm = null,

        [Range(1, int.MaxValue, ErrorMessage = "Intervalo de dias deve ser positivo.")]
        int? IntervaloDias = null
    );
}
