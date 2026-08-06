using Application.DTOs.Usuarios;

namespace Application.Interfaces {
    public interface IUsuarioService {
        Task<UsuarioResponseDto> CreateAsync(CreateUsuarioDto dto);
        Task<UsuarioResponseDto?> GetByIdAsync(string id);
        Task<IEnumerable<UsuarioResponseDto>> GetAllAsync();
        Task UpdateAsync(string id, UpdateUsuarioDto dto);
        Task DesativarAsync(string id);
        Task AtivarAsync(string id);
        Task DeleteAsync(string id);
    }
}
