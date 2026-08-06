using Application.DTOs.External;

namespace Application.Interfaces.External {
    public interface IClimaService {
        Task<PrevisaoClimaDto?> GetPrevisaoAsync(double latitude, double longitude);
    }
}
