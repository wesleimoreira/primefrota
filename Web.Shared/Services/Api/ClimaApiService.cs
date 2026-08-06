using System.Globalization;
using System.Net.Http.Json;
using Application.DTOs.External;

namespace Web.Shared.Services.Api {
    public class ClimaApiService(HttpClient httpClient) : IClimaApiService {
        public async Task<PrevisaoClimaDto?> GetPrevisaoAsync(double latitude, double longitude) {
            var lat = latitude.ToString(CultureInfo.InvariantCulture);
            var lon = longitude.ToString(CultureInfo.InvariantCulture);
            var response = await httpClient.GetAsync($"api/integracao/clima?latitude={lat}&longitude={lon}");
            if (!response.IsSuccessStatusCode) return null;
            return await response.Content.ReadFromJsonAsync<PrevisaoClimaDto>();
        }
    }
}
