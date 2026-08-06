using System.Net.Http.Headers;
using System.Text;
using Web.Shared.Services.Offline;
using Web.Shared.Services.Storage;

namespace Web.Services.Offline {

    public class SyncService : ISyncService {
        private readonly HttpClient _httpClient;
        private readonly ILocalCacheService _cache;
        private readonly IConnectivityService _connectivity;
        private readonly ISecureStorageService _storage;

        public int PendingCount { get; private set; }
        public bool IsSyncing { get; private set; }
        public event Action? SyncStateChanged;

        public SyncService(
            HttpClient httpClient,
            ILocalCacheService cache,
            IConnectivityService connectivity,
            ISecureStorageService storage) {
            _httpClient = httpClient;
            _cache = cache;
            _connectivity = connectivity;
            _storage = storage;

            _connectivity.ConnectivityChanged += async (online) => {
                if (online) await SyncAsync();
            };

            _ = LoadPendingCountAsync();
        }

        private async Task LoadPendingCountAsync() {
            List<PendingOperation> ops = await _cache.GetPendingOperationsAsync();
            PendingCount = ops.Count;
            SyncStateChanged?.Invoke();
        }

        public async Task SyncAsync() {
            if (!_connectivity.IsOnline || IsSyncing) return;

            IsSyncing = true;
            SyncStateChanged?.Invoke();

            try {
                string? token = await _storage.GetAsync("auth_token");
                if (!string.IsNullOrEmpty(token)) {
                    _httpClient.DefaultRequestHeaders.Authorization =
                        new AuthenticationHeaderValue("Bearer", token);
                }

                List<PendingOperation> ops = await _cache.GetPendingOperationsAsync();

                foreach (PendingOperation? op in ops.OrderBy(o => o.CreatedAt)) {
                    try {
                        HttpResponseMessage response;
                        StringContent? content = op.JsonBody != null
                            ? new StringContent(op.JsonBody, Encoding.UTF8, "application/json")
                            : null;

                        response = op.HttpMethod.ToUpperInvariant() switch {
                            "POST" => await _httpClient.PostAsync(op.Url, content),
                            "PUT" => await _httpClient.PutAsync(op.Url, content),
                            "DELETE" => await _httpClient.DeleteAsync(op.Url),
                            _ => throw new NotSupportedException($"HTTP method {op.HttpMethod} not supported")
                        };

                        if (response.IsSuccessStatusCode) {
                            await _cache.RemoveOperationAsync(op.Id);
                        }
                    }
                    catch {
                        // Individual operation failed — skip and try next
                    }
                }
            }
            finally {
                IsSyncing = false;
                await LoadPendingCountAsync();
            }
        }
    }
}
