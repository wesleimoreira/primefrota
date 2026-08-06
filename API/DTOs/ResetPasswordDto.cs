using System.ComponentModel.DataAnnotations;

namespace API.DTOs {
    public record ResetPasswordDto(
        [Required(ErrorMessage = "E-mail é obrigatório.")]
        [EmailAddress(ErrorMessage = "E-mail inválido.")]
        string Email,

        [Required(ErrorMessage = "Código é obrigatório.")]
        [RegularExpression(@"^\d{6}$", ErrorMessage = "Código deve conter 6 dígitos.")]
        string Code,

        [Required(ErrorMessage = "Nova senha é obrigatória.")]
        [MinLength(8, ErrorMessage = "Senha deve ter no mínimo 8 caracteres.")]
        string NewPassword
    );
}
