using Application.DTOs.GPS;
using Web.Shared.Models;

namespace Web.Shared.Services.Api {

    public interface IRastreamentoApiService {
        Task<List<PosicaoVeiculoDto>> GetPosicoesTodosVeiculosAsync();
        Task<PosicaoVeiculoDto?> GetPosicaoVeiculoAsync(Guid veiculoId);
        Task<RotaViagemDto?> GetRotaViagemAsync(Guid viagemId);
        Task<ApiResult> RegistrarPontoAsync(Guid viagemId, RegistrarPontoGPSDto dto);
        Task<ApiResult> RegistrarPontosEmLoteAsync(Guid viagemId, IEnumerable<RegistrarPontoGPSDto> pontos);
    }
}
