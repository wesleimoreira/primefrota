using System.Net.Http.Json;
using System.Text.Json.Serialization;
using Application.DTOs.External;
using Application.Interfaces.External;

namespace Infrastructure.HttpClients {
    public class FipeApiService(HttpClient httpClient) : IFipeService {
        private const string BaseUrl = "https://parallelum.com.br/fipe/api/v1";

        public async Task<List<FipeMarcaDto>> GetMarcasAsync(string tipoVeiculo = "carros") {
            List<FipeMarcaResult> results = await httpClient.GetFromJsonAsync<List<FipeMarcaResult>>($"{BaseUrl}/{tipoVeiculo}/marcas") ?? [];
            return [.. results.Select(r => new FipeMarcaDto(int.Parse(r.Codigo), r.Nome))];
        }

        public async Task<List<FipeModeloDto>> GetModelosAsync(string tipoVeiculo, int marcaId) {
            FipeModelosResult? result = await httpClient.GetFromJsonAsync<FipeModelosResult>($"{BaseUrl}/{tipoVeiculo}/marcas/{marcaId}/modelos");
            return result?.Modelos?.Select(r => new FipeModeloDto(r.Codigo, r.Nome)).ToList() ?? [];
        }

        public async Task<List<FipeAnoDto>> GetAnosAsync(string tipoVeiculo, int marcaId, int modeloId) {
            List<FipeAnoResult> results = await httpClient.GetFromJsonAsync<List<FipeAnoResult>>($"{BaseUrl}/{tipoVeiculo}/marcas/{marcaId}/modelos/{modeloId}/anos") ?? [];
            return [.. results.Select(r => new FipeAnoDto(r.Codigo, r.Nome))];
        }

        public async Task<FipeResultDto?> GetValorAsync(string tipoVeiculo, int marcaId, int modeloId, string anoId) {
            FipeValorResult? result = await httpClient.GetFromJsonAsync<FipeValorResult>($"{BaseUrl}/{tipoVeiculo}/marcas/{marcaId}/modelos/{modeloId}/anos/{anoId}");
            if (result == null) return null;

            return new FipeResultDto(
                result.Valor,
                result.Marca,
                result.Modelo,
                result.AnoModelo,
                result.Combustivel,
                result.CodigoFipe,
                result.MesReferencia);
        }

        private class FipeMarcaResult {
            [JsonPropertyName("codigo")] public string Codigo { get; set; } = "0";
            [JsonPropertyName("nome")] public string Nome { get; set; } = "";
        }

        private class FipeModelosResult {
            [JsonPropertyName("modelos")] public List<FipeModeloResult>? Modelos { get; set; }
        }

        private class FipeModeloResult {
            [JsonPropertyName("codigo")] public int Codigo { get; set; }
            [JsonPropertyName("nome")] public string Nome { get; set; } = "";
        }

        private class FipeAnoResult {
            [JsonPropertyName("codigo")] public string Codigo { get; set; } = "";
            [JsonPropertyName("nome")] public string Nome { get; set; } = "";
        }

        private class FipeValorResult {
            [JsonPropertyName("Valor")] public string Valor { get; set; } = "";
            [JsonPropertyName("Marca")] public string Marca { get; set; } = "";
            [JsonPropertyName("Modelo")] public string Modelo { get; set; } = "";
            [JsonPropertyName("AnoModelo")] public int AnoModelo { get; set; }
            [JsonPropertyName("Combustivel")] public string Combustivel { get; set; } = "";
            [JsonPropertyName("CodigoFipe")] public string CodigoFipe { get; set; } = "";
            [JsonPropertyName("MesReferencia")] public string MesReferencia { get; set; } = "";
        }
    }
}
