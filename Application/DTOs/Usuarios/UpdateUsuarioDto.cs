using System.ComponentModel.DataAnnotations;

namespace Application.DTOs.Usuarios {
    public record UpdateUsuarioDto(
        [Required(ErrorMessage = "Nome é obrigatório.")]
        [MaxLength(100, ErrorMessage = "Nome deve ter no máximo 100 caracteres.")]
        string Nome,

        [RegularExpression(@"^\d{10,11}$", ErrorMessage = "Telefone deve conter 10 ou 11 dígitos.")]
        string? Telefone
    );
}
