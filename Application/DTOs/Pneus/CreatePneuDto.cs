using System.ComponentModel.DataAnnotations;

namespace Application.DTOs.Pneus {
    public record CreatePneuDto(
        [Required(ErrorMessage = "Marca é obrigatória.")]
        [MaxLength(50, ErrorMessage = "Marca deve ter no máximo 50 caracteres.")]
        string Marca,

        [Required(ErrorMessage = "Modelo é obrigatório.")]
        [MaxLength(50, ErrorMessage = "Modelo deve ter no máximo 50 caracteres.")]
        string Modelo,

        [Required(ErrorMessage = "Vida útil em Km é obrigatória.")]
        [Range(1, int.MaxValue, ErrorMessage = "Vida útil deve ser positiva.")]
        int VidaUtilKm
    );
}
