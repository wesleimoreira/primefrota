using System.ComponentModel.DataAnnotations;

namespace API.DTOs {
    public record RegisterDto(
        [Required(ErrorMessage = "E-mail é obrigatório.")]
        [EmailAddress(ErrorMessage = "E-mail inválido.")]
        string Email,

        [Required(ErrorMessage = "Senha é obrigatória.")]
        [MinLength(8, ErrorMessage = "Senha deve ter no mínimo 8 caracteres.")]
        string Password,

        [Required(ErrorMessage = "Role é obrigatória.")]
        string Role,

        /// <summary>
        /// Vínculo com a entidade Motorista do domínio.
        /// Obrigatório quando Role = "Motorista"; ignorado nas demais roles.
        /// </summary>
        Guid? MotoristaId = null
    );
}
