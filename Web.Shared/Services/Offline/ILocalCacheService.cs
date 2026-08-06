namespace Web.Shared.Services.Offline {

    public interface ILocalCacheService {
        Task<T?> GetAsync<T>(string key) where T : class;
        Task SetAsync<T>(string key, T data) where T : class;
        Task RemoveAsync(string key);
        Task EnqueueOperationAsync(PendingOperation operation);
        Task<List<PendingOperation>> GetPendingOperationsAsync();
        Task RemoveOperationAsync(Guid operationId);
        Task ClearPendingOperationsAsync();
    }

    public class PendingOperation {
        public Guid Id { get; set; } = Guid.NewGuid();
        public string HttpMethod { get; set; } = string.Empty;
        public string Url { get; set; } = string.Empty;
        public string? JsonBody { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    }
}
