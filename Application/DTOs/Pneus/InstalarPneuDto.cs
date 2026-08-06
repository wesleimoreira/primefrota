using System.ComponentModel.DataAnnotations;

namespace Application.DTOs.Pneus {
    public record InstalarPneuDto(
        [Required(ErrorMessage = "Veículo é obrigatório.")]
        Guid VeiculoId,

        [Required(ErrorMessage = "Posição é obrigatória.")]
        [MaxLength(20, ErrorMessage = "Posição deve ter no máximo 20 caracteres.")]
        string Posicao
    );
}
