namespace Web.Shared.Services.Storage {

    public interface ISecureStorageService {
        Task<string?> GetAsync(string key);
        Task SetAsync(string key, string value);
        void Remove(string key);
    }
}
