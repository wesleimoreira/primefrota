using System.Net.Http.Json;
using Application.DTOs.Import;

namespace Web.Shared.Services.Api {

    public class ImportApiService(HttpClient httpClient) : IImportApiService {
        private readonly HttpClient _httpClient = httpClient;

        public async Task<ImportResultDto?> ValidarAsync(string entidade, Stream arquivo, string nomeArquivo) {
            return await EnviarArquivo($"api/import/{entidade}/validar", arquivo, nomeArquivo);
        }

        public async Task<ImportResultDto?> ImportarAsync(string entidade, Stream arquivo, string nomeArquivo) {
            return await EnviarArquivo($"api/import/{entidade}", arquivo, nomeArquivo);
        }

        public async Task<byte[]?> BaixarTemplateAsync(string entidade, string formato) {
            HttpResponseMessage response = await _httpClient.GetAsync($"api/import/template/{entidade}?formato={formato}");
            if (!response.IsSuccessStatusCode) return null;
            return await response.Content.ReadAsByteArrayAsync();
        }

        private async Task<ImportResultDto?> EnviarArquivo(string url, Stream arquivo, string nomeArquivo) {
            using var content = new MultipartFormDataContent();
            using var streamContent = new StreamContent(arquivo);
            content.Add(streamContent, "arquivo", nomeArquivo);

            HttpResponseMessage response = await _httpClient.PostAsync(url, content);
            if (!response.IsSuccessStatusCode) return null;
            return await response.Content.ReadFromJsonAsync<ImportResultDto>();
        }
    }
}
