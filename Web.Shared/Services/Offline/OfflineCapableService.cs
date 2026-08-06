using System.Text.Json;

namespace Web.Shared.Services.Offline {

    /// <summary>
    /// Helper methods for API services to support offline mode.
    /// Use as a composed dependency, not a base class.
    /// </summary>
    public class OfflineCapableService(ILocalCacheService cache, IConnectivityService connectivity) {
        /// <summary>
        /// Tries to fetch data from API. On failure (offline/error), returns cached data.
        /// On success, caches the result for future offline use.
        /// </summary>
        public async Task<T?> GetWithCacheAsync<T>(string cacheKey, Func<Task<T?>> apiCall) where T : class {
            if (connectivity.IsOnline) {
                try {
                    T? result = await apiCall();
                    if (result != null)
                        await cache.SetAsync(cacheKey, result);
                    return result;
                }
                catch (HttpRequestException) {
                    // Fall through to cache
                }
            }

            return await cache.GetAsync<T>(cacheKey);
        }

        /// <summary>
        /// Tries to execute a mutation. If offline, queues it for later sync.
        /// </summary>
        public async Task<bool> MutateOrQueueAsync(string httpMethod, string url, object? body = null) {
            if (connectivity.IsOnline) {
                return false; // Let caller handle normally
            }

            await cache.EnqueueOperationAsync(new PendingOperation {
                HttpMethod = httpMethod,
                Url = url,
                JsonBody = body != null ? JsonSerializer.Serialize(body) : null
            });
            return true; // Queued successfully
        }
    }
}
