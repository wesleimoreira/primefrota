using System.ComponentModel.DataAnnotations;

namespace API.DTOs {
    public record LoginDto(
        [Required(ErrorMessage = "E-mail é obrigatório.")]
        [EmailAddress(ErrorMessage = "E-mail inválido.")]
        string Email,

        [Required(ErrorMessage = "Senha é obrigatória.")]
        string Password
    );
}
