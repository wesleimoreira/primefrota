using System.Globalization;
using System.Net.Http.Json;
using Application.DTOs.External;

namespace Web.Shared.Services.Api {
    public class GeocodingApiService(HttpClient httpClient) : IGeocodingApiService {
        public async Task<List<GeocodingResultDto>> GeocodeAsync(string endereco) {
            HttpResponseMessage response = await httpClient.GetAsync($"api/integracao/geocode?endereco={Uri.EscapeDataString(endereco)}");
            if (!response.IsSuccessStatusCode) return [];
            return await response.Content.ReadFromJsonAsync<List<GeocodingResultDto>>() ?? [];
        }

        public async Task<ReverseGeocodingResultDto?> ReverseGeocodeAsync(double latitude, double longitude) {
            string lat = latitude.ToString(CultureInfo.InvariantCulture);
            string lon = longitude.ToString(CultureInfo.InvariantCulture);
            HttpResponseMessage response = await httpClient.GetAsync($"api/integracao/geocode/reverso?latitude={lat}&longitude={lon}");
            if (!response.IsSuccessStatusCode) return null;
            return await response.Content.ReadFromJsonAsync<ReverseGeocodingResultDto>();
        }
    }
}
