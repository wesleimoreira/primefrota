using System.ComponentModel.DataAnnotations;

namespace Application.DTOs.Pneus {
    public record RodizioItemDto(
        [Required(ErrorMessage = "Pneu é obrigatório.")]
        Guid PneuId,

        [Required(ErrorMessage = "Nova posição é obrigatória.")]
        [MaxLength(20, ErrorMessage = "Posição deve ter no máximo 20 caracteres.")]
        string NovaPosicao
    );

    public record RodizioPneuDto(
        [Required(ErrorMessage = "Itens são obrigatórios.")]
        [MinLength(1, ErrorMessage = "Deve haver pelo menos um item.")]
        List<RodizioItemDto> Itens
    );
}
