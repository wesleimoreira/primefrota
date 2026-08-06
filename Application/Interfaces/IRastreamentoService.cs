using Application.DTOs.GPS;

namespace Application.Interfaces {
    public interface IRastreamentoService {
        Task RegistrarPontoAsync(Guid viagemId, RegistrarPontoGPSDto dto);
        Task RegistrarPontosEmLoteAsync(Guid viagemId, IEnumerable<RegistrarPontoGPSDto> pontos);
        Task<RotaViagemDto?> GetRotaViagemAsync(Guid viagemId);
        Task<PosicaoVeiculoDto?> GetPosicaoVeiculoAsync(Guid veiculoId);
        Task<IEnumerable<PosicaoVeiculoDto>> GetPosicoesTodosVeiculosAsync();
    }
}
