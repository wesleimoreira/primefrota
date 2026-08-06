using System.IdentityModel.Tokens.Jwt;
using System.Net;
using System.Net.Http.Headers;
using System.Security.Claims;
using Web.Shared.Services.Logging;
using Web.Shared.Services.Storage;

namespace Web.Shared.Services.Auth {

    public class AuthorizationMessageHandler(
        ISecureStorageService storage,
        IAuthService authService,
        IClientLogger logger) : DelegatingHandler {

        private readonly ISecureStorageService _storage = storage;
        private readonly IAuthService _authService = authService;
        private readonly IClientLogger _logger = logger;

        // Semáforo estático: garante que apenas UMA tentativa de refresh acontece por vez,
        // mesmo com múltiplas requisições paralelas recebendo 401 simultaneamente.
        private static readonly SemaphoreSlim _refreshSemaphore = new(1, 1);

        protected override async Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken) {
            bool isMutating = request.Method == HttpMethod.Post || request.Method == HttpMethod.Put || request.Method == HttpMethod.Delete || request.Method == HttpMethod.Patch;
            if (isMutating)
                _logger.LogInfo("HttpHandler", $">>> {request.Method} {request.RequestUri?.PathAndQuery} — iniciando envio.");

            string? token = await _storage.GetAsync("auth_token");

            if (isMutating)
                _logger.LogInfo("HttpHandler", $"Token no storage: {(string.IsNullOrEmpty(token) ? "AUSENTE" : $"presente ({token.Length} chars)")}");

            // ✅ Validar token antes de enviar: evita 401 desnecessários
            if (!string.IsNullOrEmpty(token)) {
                if (IsTokenExpired(token)) {
                    _logger.LogWarning("HttpHandler", $"Token detectado como expirado ANTES de {request.Method} {request.RequestUri?.PathAndQuery} — tentando refresh preventivo.");
                    await _refreshSemaphore.WaitAsync(cancellationToken);
                    try {
                        bool refreshed = await _authService.TryRefreshTokenAsync();
                        if (refreshed) {
                            token = await _storage.GetAsync("auth_token");
                            _logger.LogInfo("HttpHandler", "Refresh preventivo bem-sucedido.");
                        }
                        else {
                            _logger.LogWarning("HttpHandler", "Refresh preventivo falhou — usuário será deslogado.");
                            return new HttpResponseMessage(HttpStatusCode.Unauthorized);
                        }
                    }
                    finally {
                        _refreshSemaphore.Release();
                    }
                }

                request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", token);
            }

            HttpResponseMessage response;
            try {
                response = await base.SendAsync(request, cancellationToken);
            }
            catch (Exception ex) {
                _logger.LogError("HttpHandler", $"EXCEÇÃO em {request.Method} {request.RequestUri?.PathAndQuery}: [{ex.GetType().Name}] {ex.Message}", ex);
                throw;
            }

            if (isMutating)
                _logger.LogInfo("HttpHandler", $"<<< {request.Method} {request.RequestUri?.PathAndQuery} — status: {(int)response.StatusCode} ({response.StatusCode})");

            if (!response.IsSuccessStatusCode && response.StatusCode != HttpStatusCode.Unauthorized && isMutating) {
                try {
                    string body = await response.Content.ReadAsStringAsync();
                    _logger.LogError("HttpHandler", $"Resposta de erro em {request.Method} {request.RequestUri?.PathAndQuery}: {(int)response.StatusCode} — Body: {(body.Length > 500 ? body[..500] + "..." : body)}");
                }
                catch { }
            }

            if (response.StatusCode != HttpStatusCode.Unauthorized)
                return response;

            _logger.LogWarning("HttpHandler", $"401 em {request.Method} {request.RequestUri?.PathAndQuery} — tentando refresh.");

            // Serializa o refresh: apenas uma requisição renova o token por vez.
            await _refreshSemaphore.WaitAsync(cancellationToken);
            try {
                // Verifica se outra requisição paralela JÁ renovou o token enquanto esperava.
                string? currentToken = await _storage.GetAsync("auth_token");
                if (!string.IsNullOrEmpty(currentToken) && currentToken != token) {
                    // Token já foi renovado por outra requisição — apenas tenta novamente.
                    HttpRequestMessage retryRequest = await CloneHttpRequestMessage(request);
                    retryRequest.Headers.Authorization = new AuthenticationHeaderValue("Bearer", currentToken);
                    HttpResponseMessage retryResponse = await base.SendAsync(retryRequest, cancellationToken);
                    _logger.LogInfo("HttpHandler", $"Token já renovado por outra req — re-tentativa {(int)retryResponse.StatusCode} em {request.RequestUri?.PathAndQuery}.");
                    return retryResponse;
                }

                // Primeira requisição a chegar: faz o refresh.
                bool refreshed = await _authService.TryRefreshTokenAsync();
                if (refreshed) {
                    string? newToken = await _storage.GetAsync("auth_token");
                    if (string.IsNullOrEmpty(newToken)) {
                        _logger.LogError("HttpHandler", "Token renovado mas novo token não está no storage!");
                        return response;
                    }

                    HttpRequestMessage retryRequest = await CloneHttpRequestMessage(request);
                    retryRequest.Headers.Authorization = new AuthenticationHeaderValue("Bearer", newToken);
                    HttpResponseMessage retryResponse = await base.SendAsync(retryRequest, cancellationToken);
                    if (retryResponse.IsSuccessStatusCode) {
                        _logger.LogInfo("HttpHandler", $"Token renovado e re-tentativa OK ({(int)retryResponse.StatusCode}) em {request.RequestUri?.PathAndQuery}.");
                    }
                    else {
                        _logger.LogError("HttpHandler", $"Token renovado mas re-tentativa retornou {(int)retryResponse.StatusCode} em {request.RequestUri?.PathAndQuery} — token recém gerado rejeitado pelo servidor!");
                    }
                    return retryResponse;
                }

                _logger.LogWarning("HttpHandler", $"Refresh falhou — retornando 401 original para {request.RequestUri?.PathAndQuery}.");
            }
            catch (Exception ex) {
                _logger.LogError("HttpHandler", $"Erro durante refresh: {ex.Message}", ex);
            }
            finally {
                _refreshSemaphore.Release();
            }

            return response;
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
                // Token malformado ou ilegível → tratar como expirado para forçar refresh proativo
                return true;
            }
            return false;
        }

        private static async Task<HttpRequestMessage> CloneHttpRequestMessage(HttpRequestMessage request) {
            var clone = new HttpRequestMessage(request.Method, request.RequestUri);

            if (request.Content != null) {
                byte[] content = await request.Content.ReadAsByteArrayAsync();
                clone.Content = new ByteArrayContent(content);

                if (request.Content.Headers.ContentType != null)
                    clone.Content.Headers.ContentType = request.Content.Headers.ContentType;
            }

            foreach (KeyValuePair<string, IEnumerable<string>> header in request.Headers)
                clone.Headers.TryAddWithoutValidation(header.Key, header.Value);

            return clone;
        }
    }
}
