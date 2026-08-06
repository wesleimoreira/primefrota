using Application.DTOs.External;

namespace Application.Interfaces.External {
    public interface IGeocodingService {
        Task<List<GeocodingResultDto>> GeocodeAsync(string endereco);
        Task<ReverseGeocodingResultDto?> ReverseGeocodeAsync(double latitude, double longitude);
    }
}
