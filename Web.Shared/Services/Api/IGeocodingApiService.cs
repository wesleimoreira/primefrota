using Application.DTOs.External;

namespace Web.Shared.Services.Api {
    public interface IGeocodingApiService {
        Task<List<GeocodingResultDto>> GeocodeAsync(string endereco);
        Task<ReverseGeocodingResultDto?> ReverseGeocodeAsync(double latitude, double longitude);
    }
}
