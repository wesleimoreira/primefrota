using System.Globalization;
using System.Net.Http.Json;
using System.Text.Json.Serialization;
using Application.DTOs.External;
using Application.Interfaces.External;

namespace Infrastructure.HttpClients {
    public class OpenMeteoClimaService(HttpClient httpClient) : IClimaService {
        public async Task<PrevisaoClimaDto?> GetPrevisaoAsync(double latitude, double longitude) {
            string lat = latitude.ToString(CultureInfo.InvariantCulture);
            string lon = longitude.ToString(CultureInfo.InvariantCulture);
            string url = $"https://api.open-meteo.com/v1/forecast?latitude={lat}&longitude={lon}" +
                      "&current_weather=true&daily=temperature_2m_max,temperature_2m_min,precipitation_sum,weathercode" +
                      "&timezone=America/Sao_Paulo&forecast_days=5";

            OpenMeteoResult? result = await httpClient.GetFromJsonAsync<OpenMeteoResult>(url);
            if (result == null) return null;

            string descricao = MapWeatherCode(result.CurrentWeather?.Weathercode ?? 0);

            var dias = new List<PrevisaoDiariaDto>();
            if (result.Daily != null) {
                for (int i = 0; i < result.Daily.Time.Count; i++) {
                    dias.Add(new PrevisaoDiariaDto(
                        DateTime.Parse(result.Daily.Time[i]),
                        result.Daily.TemperatureMax[i],
                        result.Daily.TemperatureMin[i],
                        result.Daily.PrecipitationSum[i],
                        MapWeatherCode(result.Daily.Weathercode[i])));
                }
            }

            return new PrevisaoClimaDto(
                latitude, longitude,
                result.CurrentWeather?.Temperature ?? 0,
                result.CurrentWeather?.Windspeed ?? 0,
                result.CurrentWeather?.Windspeed ?? 0,
                descricao,
                dias);
        }

        private static string MapWeatherCode(int code) => code switch {
            0 => "Ceu limpo",
            1 or 2 or 3 => "Parcialmente nublado",
            45 or 48 => "Nevoeiro",
            51 or 53 or 55 => "Garoa",
            61 or 63 or 65 => "Chuva",
            71 or 73 or 75 => "Neve",
            80 or 81 or 82 => "Pancadas de chuva",
            95 => "Tempestade",
            96 or 99 => "Tempestade com granizo",
            _ => "Indefinido"
        };

        private class OpenMeteoResult {
            [JsonPropertyName("current_weather")] public CurrentWeather? CurrentWeather { get; set; }
            [JsonPropertyName("daily")] public DailyForecast? Daily { get; set; }
        }

        private class CurrentWeather {
            [JsonPropertyName("temperature")] public double Temperature { get; set; }
            [JsonPropertyName("windspeed")] public double Windspeed { get; set; }
            [JsonPropertyName("weathercode")] public int Weathercode { get; set; }
        }

        private class DailyForecast {
            [JsonPropertyName("time")] public List<string> Time { get; set; } = [];
            [JsonPropertyName("temperature_2m_max")] public List<double> TemperatureMax { get; set; } = [];
            [JsonPropertyName("temperature_2m_min")] public List<double> TemperatureMin { get; set; } = [];
            [JsonPropertyName("precipitation_sum")] public List<double> PrecipitationSum { get; set; } = [];
            [JsonPropertyName("weathercode")] public List<int> Weathercode { get; set; } = [];
        }
    }
}
