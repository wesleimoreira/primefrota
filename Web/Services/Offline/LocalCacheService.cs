using System.Text.Json;
using Web.Shared.Services.Offline;

namespace Web.Services.Offline {

    public class LocalCacheService : ILocalCacheService {
        private const string PendingOpsKey = "__pending_operations__";

        public Task<T?> GetAsync<T>(string key) where T : class {
            string json = Preferences.Default.Get(key, string.Empty);
            if (string.IsNullOrEmpty(json)) return Task.FromResult<T?>(null);

            try {
                return Task.FromResult(JsonSerializer.Deserialize<T>(json));
            }
            catch {
                return Task.FromResult<T?>(null);
            }
        }

        public Task SetAsync<T>(string key, T data) where T : class {
            string json = JsonSerializer.Serialize(data);
            Preferences.Default.Set(key, json);
            return Task.CompletedTask;
        }

        public Task RemoveAsync(string key) {
            Preferences.Default.Remove(key);
            return Task.CompletedTask;
        }

        public async Task EnqueueOperationAsync(PendingOperation operation) {
            List<PendingOperation> ops = await GetPendingOperationsAsync();
            ops.Add(operation);
            await SetAsync(PendingOpsKey, ops);
        }

        public async Task<List<PendingOperation>> GetPendingOperationsAsync() {
            return await GetAsync<List<PendingOperation>>(PendingOpsKey) ?? [];
        }

        public async Task RemoveOperationAsync(Guid operationId) {
            List<PendingOperation> ops = await GetPendingOperationsAsync();
            ops.RemoveAll(o => o.Id == operationId);
            await SetAsync(PendingOpsKey, ops);
        }

        public async Task ClearPendingOperationsAsync() {
            await RemoveAsync(PendingOpsKey);
        }
    }
}
