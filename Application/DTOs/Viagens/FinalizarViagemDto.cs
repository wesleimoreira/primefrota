using System.ComponentModel.DataAnnotations;

namespace Application.DTOs.Viagens {
    public record FinalizarViagemDto(
        [Required(ErrorMessage = "Data de chegada é obrigatória.")]
        DateTime DataChegada,

        [Required(ErrorMessage = "Km de chegada é obrigatório.")]
        [Range(0, int.MaxValue, ErrorMessage = "Km de chegada deve ser positivo.")]
        int KmChegada
    );
}
