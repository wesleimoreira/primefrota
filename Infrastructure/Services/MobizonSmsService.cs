using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text;
using System.Text.Json.Serialization;
using Application.Interfaces;
using Domain.Entities;
using Domain.Enums;
using Domain.Interfaces;
using Microsoft.Extensions.Logging;

namespace Infrastructure.Services {
    public class MobizonSmsService(HttpClient httpClient, IConfiguracaoIntegracaoRepository integracaoRepo, ILogger<MobizonSmsService> logger) : ISmsService {

        public async Task<bool> SendAsync(string phoneNumber, string message) {
            try {
                (string? apiKey, string? apiDomain) = await GetCredenciaisAsync();

                if (string.IsNullOrEmpty(apiKey)) {
                    logger.LogWarning("SMS não configurado para esta empresa. SMS para {Phone} não enviado.", phoneNumber);
                    return false;
                }

                string recipient = FormatPhoneNumber(phoneNumber);
                if (string.IsNullOrEmpty(recipient)) {
                    logger.LogWarning("Telefone inválido para SMS: {Phone}", phoneNumber);
                    return false;
                }

                string url = $"https://{apiDomain}/service/Message/SendSmsMessage?output=json&api=v1&apiKey={apiKey}";

                // Use FormUrlEncodedContent with UTF-8 (mais simples e menos propenso a erros)
                var formData = new FormUrlEncodedContent(new Dictionary<string, string> {
                    ["recipient"] = recipient,
                    ["text"] = message
                });

                // Força UTF-8 explicitamente no header Content-Type
                formData.Headers.ContentType = new MediaTypeHeaderValue("application/x-www-form-urlencoded") { CharSet = "utf-8" };

                // Adiciona hints Accept-Charset
                if (!httpClient.DefaultRequestHeaders.AcceptCharset.Any(h => h.Value?.Equals("utf-8", StringComparison.OrdinalIgnoreCase) == true))
                    httpClient.DefaultRequestHeaders.AcceptCharset.Add(new StringWithQualityHeaderValue("utf-8"));
                if (!httpClient.DefaultRequestHeaders.AcceptCharset.Any(h => h.Value?.Equals("iso-8859-1", StringComparison.OrdinalIgnoreCase) == true))
                    httpClient.DefaultRequestHeaders.AcceptCharset.Add(new StringWithQualityHeaderValue("iso-8859-1"));

                // Para diagnóstico: log do corpo e bytes UTF-8
                try {
                    string? content = await formData.ReadAsStringAsync();
                    byte[] bytes = Encoding.UTF8.GetBytes(content ?? string.Empty);
                    logger.LogDebug("Mobizon request URL: {Url}", url);
                    logger.LogDebug("Mobizon form body (UTF-8): {Body}", content);
                    logger.LogDebug("Mobizon form body bytes (UTF-8 hex): {Hex}", Convert.ToHexString(bytes));
                }
                catch (Exception ex) {
                    logger.LogDebug(ex, "Failed to log Mobizon form body");
                }

                logger.LogInformation("Enviando SMS via Mobizon para {Phone}", recipient);
                HttpResponseMessage response = await httpClient.PostAsync(url, formData);
                MobizonResponse? result = await response.Content.ReadFromJsonAsync<MobizonResponse>();

                if (result?.Code == 0) {
                    logger.LogInformation("SMS enviado com sucesso para {Phone} via Mobizon. MessageId: {MessageId}", recipient, result.Data?.MessageId);
                    return true;
                }

                logger.LogWarning("Mobizon retornou erro {Code}: {Message} para {Phone}. Response: {ResponseContent}", 
                    result?.Code, result?.Message, recipient, await response.Content.ReadAsStringAsync());
                return false;
            }
            catch (HttpRequestException ex) {
                logger.LogError(ex, "Erro de conexão ao enviar SMS via Mobizon para {Phone}. Verifique domínio/conectividade", phoneNumber);
                return false;
            }
            catch (Exception ex) {
                logger.LogError(ex, "Erro ao enviar SMS via Mobizon para {Phone}", phoneNumber);
                return false;
            }
        }

        private async Task<(string apiKey, string apiDomain)> GetCredenciaisAsync() {
            ConfiguracaoIntegracao? config = await integracaoRepo.GetByTipoAsync(TipoIntegracao.Sms);

            if (config is { Ativo: true }) {
                string? key = config.GetConfig("ApiKey");
                string domain = config.GetConfig("ApiDomain") ?? "api.mobizon.com.br";
                if (!string.IsNullOrEmpty(key))
                    return (key, domain);
            }

            return (string.Empty, string.Empty);
        }

        private static string FormatPhoneNumber(string phoneNumber) {
            if (string.IsNullOrWhiteSpace(phoneNumber)) return string.Empty;

            string digits = new(phoneNumber.Where(char.IsDigit).ToArray());

            // Se já começa com 55 e tem 12+ dígitos, é válido
            if (digits.StartsWith("55") && digits.Length >= 12)
                return digits;

            // Se tem 10 ou 11 dígitos (formato brasileiro sem código país), adiciona 55
            if (digits.Length == 10 || digits.Length == 11)
                return $"55{digits}";

            // Retorna vazio se inválido
            return string.Empty;
        }

        private class MobizonResponse {
            [JsonPropertyName("code")]
            public int Code { get; set; }

            [JsonPropertyName("data")]
            public MobizonData? Data { get; set; }

            [JsonPropertyName("message")]
            public string? Message { get; set; }
        }

        private class MobizonData {
            [JsonPropertyName("campaignId")]
            public string? CampaignId { get; set; }

            [JsonPropertyName("messageId")]
            public string? MessageId { get; set; }

            [JsonPropertyName("status")]
            public int? Status { get; set; }
        }
    }
}
