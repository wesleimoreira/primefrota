using System.ComponentModel.DataAnnotations;
using Domain.Enums;

namespace Application.DTOs.Usuarios {
    public record CreateUsuarioDto(
        [Required(ErrorMessage = "Nome é obrigatório.")]
        [MaxLength(100, ErrorMessage = "Nome deve ter no máximo 100 caracteres.")]
        string Nome,

        [Required(ErrorMessage = "E-mail é obrigatório.")]
        [EmailAddress(ErrorMessage = "E-mail inválido.")]
        string Email,

        [RegularExpression(@"^\d{10,11}$", ErrorMessage = "Telefone deve conter 10 ou 11 dígitos.")]
        string? Telefone,

        [Required(ErrorMessage = "Senha é obrigatória.")]
        [MinLength(8, ErrorMessage = "Senha deve ter no mínimo 8 caracteres.")]
        string Senha,

        PerfilUsuario Perfil,

        Guid? MotoristaId = null
    );
}
