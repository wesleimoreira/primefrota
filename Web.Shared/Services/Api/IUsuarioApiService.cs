using Application.DTOs.Usuarios;
using Web.Shared.Models;

namespace Web.Shared.Services.Api {

    public interface IUsuarioApiService {
        Task<List<UsuarioResponseDto>> GetAllAsync();
        Task<UsuarioResponseDto?> GetByIdAsync(string id);
        Task<ApiResult> CreateAsync(CreateUsuarioDto dto);
        Task<ApiResult> UpdateAsync(string id, UpdateUsuarioDto dto);
        Task<ApiResult> DesativarAsync(string id);
        Task<ApiResult> AtivarAsync(string id);
        Task<ApiResult> DeleteAsync(string id);
    }
}
