namespace Web.Shared.Services.Api {

    public class ExportApiService : IExportApiService {
        private readonly HttpClient _httpClient;

        public ExportApiService(HttpClient httpClient) {
            _httpClient = httpClient;
        }

        public async Task<byte[]?> ExportarExcelAsync(string endpoint) {
            var response = await _httpClient.GetAsync($"api/export/{endpoint}");
            if (!response.IsSuccessStatusCode) return null;
            return await response.Content.ReadAsByteArrayAsync();
        }

        public async Task<byte[]?> ExportarPdfAsync(string endpoint) {
            var response = await _httpClient.GetAsync($"api/export/{endpoint}");
            if (!response.IsSuccessStatusCode) return null;
            return await response.Content.ReadAsByteArrayAsync();
        }
    }
}
