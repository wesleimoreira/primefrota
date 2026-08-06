using System.ComponentModel.DataAnnotations;

namespace Application.DTOs.Agendamentos {
    public record UpdateAgendamentoDto(
        [Required(ErrorMessage = "Descrição é obrigatória.")]
        [MaxLength(500, ErrorMessage = "Descrição deve ter no máximo 500 caracteres.")]
        string Descricao,

        [Range(1, int.MaxValue, ErrorMessage = "Intervalo de Km deve ser positivo.")]
        int? IntervaloKm = null,

        [Range(1, int.MaxValue, ErrorMessage = "Intervalo de dias deve ser positivo.")]
        int? IntervaloDias = null
    );
}
