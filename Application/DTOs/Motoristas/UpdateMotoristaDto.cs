using System.ComponentModel.DataAnnotations;
using Domain.Enums;

namespace Application.DTOs.Motoristas {
    public record UpdateMotoristaDto(
        [Required(ErrorMessage = "Nome é obrigatório.")]
        [MaxLength(100, ErrorMessage = "Nome deve ter no máximo 100 caracteres.")]
        string Nome,

        [RegularExpression(@"^\d{10,11}$", ErrorMessage = "Telefone deve conter 10 ou 11 dígitos.")]
        string Telefone,

        [EmailAddress(ErrorMessage = "E-mail inválido.")]
        string Email,

        DateTime? ValidadeCNH,
        CategoriaCNH? CategoriaCNH = null
    );
}
