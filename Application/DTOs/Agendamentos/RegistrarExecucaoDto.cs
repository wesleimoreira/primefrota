using System.ComponentModel.DataAnnotations;

namespace Application.DTOs.Agendamentos {
    public record RegistrarExecucaoDto(
        [Required(ErrorMessage = "Km é obrigatório.")]
        [Range(0, int.MaxValue, ErrorMessage = "Km deve ser positivo.")]
        int Km,

        [Required(ErrorMessage = "Data é obrigatória.")]
        DateTime Data
    );
}
