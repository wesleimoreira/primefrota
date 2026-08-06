using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using Microsoft.AspNetCore.Components.Authorization;
using Web.Shared.Services.Logging;
using Web.Shared.Services.Storage;

namespace Web.Shared.Services.Auth {

    public class CustomAuthenticationStateProvider(
        ISecureStorageService storage,
        IClientLogger logger,
        ITokenPersistenceService persistence) : AuthenticationStateProvider {
        private readonly ISecureStorageService _storage = storage;
        private readonly IClientLogger _logger = logger;
        private readonly ITokenPersistenceService _persistence = persistence;
        private readonly ClaimsPrincipal _anonymous = new(new ClaimsIdentity());

        public override async Task<AuthenticationState> GetAuthenticationStateAsync() {
            string? token = await _storage.GetAsync("auth_token");

            if (string.IsNullOrEmpty(token))
                return new AuthenticationState(_anonymous);

            // ✅ Verificar se token está expirado
            if (IsTokenExpired(token)) {
                _logger.LogWarning("AuthState", "Token expirado detectado no GetAuthenticationStateAsync — deslogando usuário.");
                MarkUserAsLoggedOut();
                return new AuthenticationState(_anonymous);
            }

            IEnumerable<Claim>? claims = ParseClaimsFromJwt(token);
            if (claims == null)
                return new AuthenticationState(_anonymous);

            var identity = new ClaimsIdentity(claims, "jwt", "email", "role");
            var user = new ClaimsPrincipal(identity);
            return new AuthenticationState(user);
        }

        /// <param name="notifyChanged">
        /// true  → login explícito: notifica o Blazor para re-renderizar AuthorizeView.<br/>
        /// false → renovação silenciosa de token: atualiza só o cache sem disparar re-render,
        ///         evitando que NavMenu e a página atual sejam descartados e recriados.
        /// </param>
        public async Task MarkUserAsAuthenticated(string accessToken, string? refreshToken, bool notifyChanged = true) {
            await _storage.SetAsync("auth_token", accessToken);

            if (!string.IsNullOrEmpty(refreshToken))
                await _storage.SetAsync("refresh_token", refreshToken);

            await _persistence.PersistTokensAsync(accessToken, refreshToken);

            if (!notifyChanged)
                return;

            IEnumerable<Claim>? claims = ParseClaimsFromJwt(accessToken);
            if (claims == null) {
                _logger.LogError("AuthState", "Falha ao parsear JWT após autenticação — token malformado. Deslogando.");
                MarkUserAsLoggedOut();
                return;
            }

            var identity = new ClaimsIdentity(claims, "jwt", "email", "role");
            var user = new ClaimsPrincipal(identity);
            NotifyAuthenticationStateChanged(Task.FromResult(new AuthenticationState(user)));
        }

        public void MarkUserAsLoggedOut() {
            _storage.Remove("auth_token");
            _storage.Remove("refresh_token");
            _ = _persistence.ClearTokensAsync();
            _logger.LogInfo("AuthState", "Usuário deslogado — tokens removidos do storage.");
            NotifyAuthenticationStateChanged(Task.FromResult(new AuthenticationState(_anonymous)));
        }

        public async Task<string?> GetAccessTokenAsync() {
            return await _storage.GetAsync("auth_token");
        }

        public async Task<string?> GetRefreshTokenAsync() {
            return await _storage.GetAsync("refresh_token");
        }

        private IEnumerable<Claim>? ParseClaimsFromJwt(string token) {
            try {
                var handler = new JwtSecurityTokenHandler();
                JwtSecurityToken jwt = handler.ReadJwtToken(token);
                return jwt.Claims;
            }
            catch (Exception ex) {
                _logger.LogError("AuthState", "Falha ao parsear JWT.", ex);
                return null;
            }
        }

        /// <summary>
        /// Verifica se um JWT está expirado inspecionando a claim 'exp'.
        /// Margem de segurança: 30 segundos antes da expiração real.
        /// </summary>
        private static bool IsTokenExpired(string token) {
            try {
                var handler = new JwtSecurityTokenHandler();
                JwtSecurityToken jwt = handler.ReadJwtToken(token);
                Claim? expClaim = jwt.Claims.FirstOrDefault(c => c.Type == "exp");

                if (expClaim == null)
                    return false;

                if (long.TryParse(expClaim.Value, out long unixTime)) {
                    DateTime expirationTime = DateTimeOffset.FromUnixTimeSeconds(unixTime).UtcDateTime;
                    // ✅ Margem de segurança: considera expirado se faltam menos de 30 segundos
                    return expirationTime <= DateTime.UtcNow.AddSeconds(30);
                }
            }
            catch {
                // Token malformado ou ilegível → tratar como expirado
                return true;
            }
            return false;
        }
    }
}
