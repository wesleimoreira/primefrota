namespace Web.Shared.Services.Auth {

    public interface ITokenPersistenceService {
        /// <summary>
        /// Restaura tokens do storage persistente (localStorage/SecureStorage) para o
        /// ISecureStorageService em memória. Chamado no init do circuito/app.
        /// </summary>
        Task RestoreTokensAsync();

        /// <summary>
        /// Persiste tokens no storage de longa duração. Chamado após login ou refresh.
        /// </summary>
        Task PersistTokensAsync(string accessToken, string? refreshToken);

        /// <summary>
        /// Remove tokens do storage de longa duração. Chamado no logout.
        /// </summary>
        Task ClearTokensAsync();
    }
}
