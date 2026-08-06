using Application.DTOs.External;

namespace Application.Interfaces.External {
    public interface IFipeService {
        Task<List<FipeMarcaDto>> GetMarcasAsync(string tipoVeiculo = "carros");
        Task<List<FipeModeloDto>> GetModelosAsync(string tipoVeiculo, int marcaId);
        Task<List<FipeAnoDto>> GetAnosAsync(string tipoVeiculo, int marcaId, int modeloId);
        Task<FipeResultDto?> GetValorAsync(string tipoVeiculo, int marcaId, int modeloId, string anoId);
    }
}
