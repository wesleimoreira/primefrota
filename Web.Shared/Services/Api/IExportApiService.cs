namespace Web.Shared.Services.Api {

    public interface IExportApiService {
        Task<byte[]?> ExportarExcelAsync(string endpoint);
        Task<byte[]?> ExportarPdfAsync(string endpoint);
    }
}
