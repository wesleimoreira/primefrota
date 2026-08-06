using System.ComponentModel.DataAnnotations;
using Domain.Enums;

namespace Application.DTOs.Motoristas {
    public record CreateMotoristaDto(
        [Required(ErrorMessage = "Nome é obrigatório.")]
        [MaxLength(100, ErrorMessage = "Nome deve ter no máximo 100 caracteres.")]
        string Nome,

        [Required(ErrorMessage = "CNH é obrigatória.")]
        [RegularExpression(@"^\d{11}$", ErrorMessage = "CNH deve conter 11 dígitos.")]
        string CNH,

        [Required(ErrorMessage = "Telefone é obrigatório.")]
        [RegularExpression(@"^\d{10,11}$", ErrorMessage = "Telefone deve conter 10 ou 11 dígitos.")]
        string Telefone,

        [Required(ErrorMessage = "E-mail é obrigatório.")]
        [EmailAddress(ErrorMessage = "E-mail inválido.")]
        string Email,

        [Required(ErrorMessage = "Validade da CNH é obrigatória.")]
        DateTime ValidadeCNH,

        CategoriaCNH CategoriaCNH = CategoriaCNH.B,

        string? Senha = null
    );
}
