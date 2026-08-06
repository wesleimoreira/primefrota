using Application.DTOs.External;

namespace Web.Shared.Services.Api {
    public interface IFipeApiService {
        Task<List<FipeMarcaDto>> GetMarcasAsync(string tipo = "carros");
        Task<List<FipeModeloDto>> GetModelosAsync(string tipo, int marcaId);
        Task<List<FipeAnoDto>> GetAnosAsync(string tipo, int marcaId, int modeloId);
        Task<FipeResultDto?> GetValorAsync(string tipo, int marcaId, int modeloId, string anoId);
    }
}
