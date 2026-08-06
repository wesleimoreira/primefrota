using System.IdentityModel.Tokens.Jwt;
using System.Net;
using System.Net.Http.Json;
using System.Security.Claims;
using Web.Shared.Services.Logging;

namespace Web.Shared.Services.Auth {

    public class AuthService(HttpClient httpClient, CustomAuthenticationStateProvider authStateProvider, IClientLogger logger) : IAuthService
    {
        private readonly HttpClient _httpClient = httpClient;
        private readonly CustomAuthenticationStateProvider _authStateProvider = authStateProvider;
        private readonly IClientLogger _logger = logger;

        public async Task<(bool Success, string? Error)> LoginAsync(string email, string password) {
            try {
                HttpResponseMessage response = await _httpClient.PostAsJsonAsync("api/auth/login", new { email, password });

                if (!response.IsSuccessStatusCode) {
                    try {
                        ErrorResponse? err = await response.Content.ReadFromJsonAsync<ErrorResponse>();
                        if (!string.IsNullOrWhiteSpace(err?.Error))
                            return (false, err.Error);
                    }
                    catch { }

                    return response.StatusCode == HttpStatusCode.Unauthorized
                        ? (false, "Email ou senha inválidos")
                        : (false, "Falha ao realizar login. Tente novamente.");
                }

                TokenResponse? result = await response.Content.ReadFromJsonAsync<TokenResponse>();

                if (result?.AccessToken == null)
                    return (false, "Token não recebido. Contate o suporte.");

                _logger.LogInfo("AuthService", $"Login bem-sucedido. AT recebido ({result.AccessToken.Length} chars).");
                await _authStateProvider.MarkUserAsAuthenticated(result.AccessToken, result.RefreshToken);
                return (true, null);
            }
            catch (HttpRequestException) {
                return (false, "Sem conexão com o servidor. Verifique sua internet.");
            }
            catch (TaskCanceledException) {
                return (false, "Tempo de resposta esgotado. Tente novamente.");
            }
            catch (Exception ex) {
                return (false, $"Erro inesperado: {ex.Message}");
            }
        }

        public async Task<bool> TryRefreshTokenAsync() {
            string? refreshToken = await _authStateProvider.GetRefreshTokenAsync();
            if (string.IsNullOrEmpty(refreshToken)) {
                _logger.LogWarning("AuthService", "TryRefresh: RefreshToken ausente no storage — abortando sem logout.");
                return false;
            }

            // ✅ Verificar se refresh token está expirado ANTES de enviar
            if (IsRefreshTokenExpired(refreshToken)) {
                _logger.LogWarning("AuthService", "TryRefresh: Refresh token expirado — deslogando.");
                _authStateProvider.MarkUserAsLoggedOut();
                return false;
            }

            HttpResponseMessage response;
            try {
                response = await _httpClient.PostAsJsonAsync("api/auth/refresh", new { refreshToken });
            }
            catch (HttpRequestException ex) {
                _logger.LogWarning("AuthService", $"TryRefresh: erro de rede — {ex.Message}. Não deslogando.");
                return false;
            }
            catch (Exception ex) {
                _logger.LogError("AuthService", $"TryRefresh: erro inesperado — {ex.Message}", ex);
                return false;
            }

            // 401/403 = RT revogado ou expirado → desloga.
            if (response.StatusCode is HttpStatusCode.Unauthorized or HttpStatusCode.Forbidden) {
                string body = await LerCorpoSeguro(response);
                _logger.LogError("AuthService", $"TryRefresh: servidor retornou {(int)response.StatusCode} ({response.StatusCode}) — RT revogado. Body: {body}. Deslogando.");
                _authStateProvider.MarkUserAsLoggedOut();
                return false;
            }

            if (!response.IsSuccessStatusCode) {
                string body = await LerCorpoSeguro(response);
                _logger.LogError("AuthService", $"TryRefresh: servidor retornou {(int)response.StatusCode} ({response.StatusCode}) — Body: {body}");
                return false;
            }

            // RT antigo já foi revogado pelo servidor neste ponto (rotação).
            TokenResponse? result;
            try {
                result = await response.Content.ReadFromJsonAsync<TokenResponse>();
            }
            catch (Exception ex) {
                _logger.LogError("AuthService", "TryRefresh: falha ao desserializar resposta do refresh. RT antigo já foi revogado → deslogando.", ex);
                _authStateProvider.MarkUserAsLoggedOut();
                return false;
            }

            if (result?.AccessToken == null) {
                _logger.LogError("AuthService", "TryRefresh: AccessToken nulo na resposta. RT antigo já foi revogado → deslogando.");
                _authStateProvider.MarkUserAsLoggedOut();
                return false;
            }

            _logger.LogInfo("AuthService", $"TryRefresh: novo AT recebido ({result.AccessToken.Length} chars).");
            await _authStateProvider.MarkUserAsAuthenticated(result.AccessToken, result.RefreshToken, notifyChanged: false);
            return true;
        }

        public async Task LogoutAsync() {
            string? accessToken = await _authStateProvider.GetAccessTokenAsync();
            if (!string.IsNullOrEmpty(accessToken)) {
                try {
                    using var cts = new CancellationTokenSource(TimeSpan.FromSeconds(5));
                    using var request = new HttpRequestMessage(HttpMethod.Post, "api/auth/revoke");
                    request.Headers.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", accessToken);
                    await _httpClient.SendAsync(request, cts.Token);
                }
                catch {
                    // Falha silenciosa: logout local prossegue sempre.
                }
            }

            _authStateProvider.MarkUserAsLoggedOut();
        }

        private static async Task<string> LerCorpoSeguro(HttpResponseMessage response) {
            try {
                string body = await response.Content.ReadAsStringAsync();
                return body.Length > 300 ? body[..300] + "..." : body;
            }
            catch {
                return "(falha ao ler body)";
            }
        }

        /// <summary>
        /// Verifica se o refresh token está expirado.
        /// O refresh token é um token opaco (não JWT), então a verificação local
        /// só é possível se tiver formato JWT. Caso contrário, delega ao servidor.
        /// </summary>
        private static bool IsRefreshTokenExpired(string token) {
            // Refresh tokens opacos (não-JWT) não podem ser verificados localmente.
            // Formato JWT mínimo: 3 segmentos separados por ponto.
            if (token.Count(c => c == '.') != 2)
                return false;

            try {
                var handler = new JwtSecurityTokenHandler();
                JwtSecurityToken jwt = handler.ReadJwtToken(token);
                Claim? expClaim = jwt.Claims.FirstOrDefault(c => c.Type == "exp");

                if (expClaim == null)
                    return false;

                if (long.TryParse(expClaim.Value, out long unixTime)) {
                    var expirationTime = DateTimeOffset.FromUnixTimeSeconds(unixTime).UtcDateTime;
                    return expirationTime <= DateTime.UtcNow.AddSeconds(30);
                }
            }
            catch {
                // Falha ao parsear → delegar validação ao servidor
            }
            return false;
        }

        public async Task<(bool Success, string? Message)> ForgotPasswordAsync(string email)
        {
            try
            {
                HttpResponseMessage response = await _httpClient.PostAsJsonAsync("api/auth/forgot-password", new { email });

                SuccessMessage? success = await response.Content.ReadFromJsonAsync<SuccessMessage>();

                _logger.LogInfo("AuthService", $"Código se recuperação de senha enviado");                

                return (true, success?.Message);
            }
            catch (HttpRequestException)
            {
                return (false, "Sem conexão com o servidor. Verifique sua internet.");
            }
            catch (TaskCanceledException)
            {
                return (false, "Tempo de resposta esgotado. Tente novamente.");
            }
            catch (Exception ex)
            {
                return (false, $"Erro inesperado: {ex.Message}");
            }
        }

        public async Task<(bool Success, string? Message)> ResetPassword(string email, string code, string newPassword)
        {
            try
            {
                HttpResponseMessage response = await _httpClient.PostAsJsonAsync("api/auth/reset-password", new { email, code, newPassword });

                if(!response.IsSuccessStatusCode)
                {
                    ErrorResponse? error = await response.Content.ReadFromJsonAsync<ErrorResponse>();
                    return (false, error?.Error);
                }

                _logger.LogInfo("AuthService", $"Código se recuperação de senha enviado");

                SuccessMessage ? success = await response.Content.ReadFromJsonAsync<SuccessMessage>();   
                return (true, success?.Message);
            }
            catch (HttpRequestException)
            {
                return (false, "Sem conexão com o servidor. Verifique sua internet.");
            }
            catch (TaskCanceledException)
            {
                return (false, "Tempo de resposta esgotado. Tente novamente.");
            }
            catch (Exception ex)
            {
                return (false, $"Erro inesperado: {ex.Message}");
            }
        }

        private record TokenResponse(string AccessToken, string RefreshToken);
        private record ErrorResponse(string Error);
        private record SuccessMessage(string Message);
    }
}
