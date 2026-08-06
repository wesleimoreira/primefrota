using System.ComponentModel.DataAnnotations;

namespace API.DTOs {
    public record RefreshTokenDto(
        [Required(ErrorMessage = "Refresh token é obrigatório.")]
        string RefreshToken
    );
}
