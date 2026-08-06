using Application.DTOs.External;

namespace Web.Shared.Services.Api {
    public interface IClimaApiService {
        Task<PrevisaoClimaDto?> GetPrevisaoAsync(double latitude, double longitude);
    }
}
