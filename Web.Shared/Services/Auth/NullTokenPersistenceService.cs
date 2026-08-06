namespace Web.Shared.Services.Auth {

    /// <summary>
    /// Implementação no-op para MAUI: o SecureStorage nativo já persiste os tokens.
    /// </summary>
    public class NullTokenPersistenceService : ITokenPersistenceService {
        public Task RestoreTokensAsync() => Task.CompletedTask;
        public Task PersistTokensAsync(string accessToken, string? refreshToken) => Task.CompletedTask;
        public Task ClearTokensAsync() => Task.CompletedTask;
    }
}
