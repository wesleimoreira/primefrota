using System.Collections.Concurrent;
using System.Text.Json;
using Web.Shared.Services.Offline;

namespace Web.Browser.Services {

    /// <summary>
    /// Implementação in-memory de ILocalCacheService para Blazor Server.
    /// Dados não persistem entre reconnects — offline mode não se aplica ao browser.
    /// </summary>
    public class BrowserLocalCacheService : ILocalCacheService {
        private readonly ConcurrentDictionary<string, string> _cache = new();
        private readonly List<PendingOperation> _queue = [];

        public Task<T?> GetAsync<T>(string key) where T : class {
            if (_cache.TryGetValue(key, out string? json))
                return Task.FromResult(JsonSerializer.Deserialize<T>(json));
            return Task.FromResult<T?>(null);
        }

        public Task SetAsync<T>(string key, T data) where T : class {
            _cache[key] = JsonSerializer.Serialize(data);
            return Task.CompletedTask;
        }

        public Task RemoveAsync(string key) {
            _cache.TryRemove(key, out _);
            return Task.CompletedTask;
        }

        public Task EnqueueOperationAsync(PendingOperation operation) {
            _queue.Add(operation);
            return Task.CompletedTask;
        }

        public Task<List<PendingOperation>> GetPendingOperationsAsync() =>
            Task.FromResult(new List<PendingOperation>(_queue));

        public Task RemoveOperationAsync(Guid operationId) {
            _queue.RemoveAll(o => o.Id == operationId);
            return Task.CompletedTask;
        }

        public Task ClearPendingOperationsAsync() {
            _queue.Clear();
            return Task.CompletedTask;
        }
    }
}
