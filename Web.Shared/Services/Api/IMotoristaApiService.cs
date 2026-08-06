using Application.DTOs.Motoristas;
using Application.DTOs.Multas;
using Application.DTOs.Score;
using Application.DTOs.Viagens;
using Web.Shared.Models;

namespace Web.Shared.Services.Api {

    public interface IMotoristaApiService {
        Task<List<MotoristaResponseDto>> GetAllAsync();
        Task<MotoristaResponseDto?> GetByIdAsync(Guid id);
        Task<ApiResult> CreateAsync(CreateMotoristaDto dto);
        Task<ApiResult> UpdateAsync(Guid id, UpdateMotoristaDto dto);
        Task<ApiResult> DeleteAsync(Guid id);

        // â”€â”€ Painel do Motorista logado â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€
        Task<MotoristaResponseDto?> GetMeuPerfilAsync();
        Task<ScoreMotoristaDto?> GetMeuScoreAsync();
        Task<List<ViagemResponseDto>> GetMinhasViagensAsync();
        Task<List<MultaResponseDto>> GetMinhasMultasAsync();
    }
}
