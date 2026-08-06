using Domain.Enums;

namespace Application.DTOs.Usuarios {
    public record UsuarioResponseDto(
        string Id,
        string Nome,
        string Email,
        string? Telefone,
        PerfilUsuario Perfil,
        bool Ativo
    );
}
