using System.Collections.Concurrent;
using Web.Shared.Services.Storage;

namespace Web.Services.Storage {

    public class SecureStorageService : ISecureStorageService {
        private readonly ConcurrentDictionary<string, string> _cache = new();

        public async Task<string?> GetAsync(string key) {
            if (_cache.TryGetValue(key, out var cached))
                return cached;

            try {
                string? value = await SecureStorage.Default.GetAsync(key);
                if (!string.IsNullOrEmpty(value))
                    _cache[key] = value;
                return value;
            }
            catch {
                return null;
            }
        }

        public async Task SetAsync(string key, string value) {
            _cache[key] = value;
            try {
                await SecureStorage.Default.SetAsync(key, value);
            }
            catch { }
        }

        public void Remove(string key) {
            _cache.TryRemove(key, out _);
            try { SecureStorage.Default.Remove(key); } catch { }
        }
    }
}
