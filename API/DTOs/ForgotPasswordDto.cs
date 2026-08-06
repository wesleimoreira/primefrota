using System.ComponentModel.DataAnnotations;

namespace API.DTOs {
    public record ForgotPasswordDto(
        [Required(ErrorMessage = "E-mail é obrigatório.")]
        [EmailAddress(ErrorMessage = "E-mail inválido.")]
        string Email
    );
}
