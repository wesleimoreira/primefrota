using System.Net.Http.Json;
using System.Text.Json.Serialization;
using Application.DTOs.External;
using Application.Interfaces.External;

namespace Infrastructure.HttpClients {
    public class NominatimGeocodingService(HttpClient httpClient) : IGeocodingService {
        public async Task<List<GeocodingResultDto>> GeocodeAsync(string endereco) {
            string url = $"https://nominatim.openstreetmap.org/search?q={Uri.EscapeDataString(endereco)}&format=json&limit=5&countrycodes=br";
            httpClient.DefaultRequestHeaders.UserAgent.ParseAdd("FrotaApp/1.0");

            List<NominatimResult> results = await httpClient.GetFromJsonAsync<List<NominatimResult>>(url) ?? [];

            return [.. results.Select(r => new GeocodingResultDto(
                r.DisplayName,
                double.Parse(r.Lat, System.Globalization.CultureInfo.InvariantCulture),
                double.Parse(r.Lon, System.Globalization.CultureInfo.InvariantCulture)))];
        }

        public async Task<ReverseGeocodingResultDto?> ReverseGeocodeAsync(double latitude, double longitude) {
            string url = $"https://nominatim.openstreetmap.org/reverse?lat={latitude.ToString(System.Globalization.CultureInfo.InvariantCulture)}&lon={longitude.ToString(System.Globalization.CultureInfo.InvariantCulture)}&format=json";
            httpClient.DefaultRequestHeaders.UserAgent.ParseAdd("FrotaApp/1.0");

            NominatimReverseResult? result = await httpClient.GetFromJsonAsync<NominatimReverseResult>(url);
            if (result == null) return null;

            return new ReverseGeocodingResultDto(
                result.DisplayName,
                result.Address?.Road,
                result.Address?.City ?? result.Address?.Town,
                result.Address?.State,
                result.Address?.Country);
        }

        private class NominatimResult {
            [JsonPropertyName("display_name")] public string DisplayName { get; set; } = "";
            [JsonPropertyName("lat")] public string Lat { get; set; } = "0";
            [JsonPropertyName("lon")] public string Lon { get; set; } = "0";
        }

        private class NominatimReverseResult {
            [JsonPropertyName("display_name")] public string DisplayName { get; set; } = "";
            [JsonPropertyName("address")] public NominatimAddress? Address { get; set; }
        }

        private class NominatimAddress {
            [JsonPropertyName("road")] public string? Road { get; set; }
            [JsonPropertyName("city")] public string? City { get; set; }
            [JsonPropertyName("town")] public string? Town { get; set; }
            [JsonPropertyName("state")] public string? State { get; set; }
            [JsonPropertyName("country")] public string? Country { get; set; }
        }
    }
}
