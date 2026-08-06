using Application.Interfaces;
using Domain.Entities;
using Domain.Enums;
using Domain.Interfaces;
using MailKit.Net.Smtp;
using MailKit.Security;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using MimeKit;

namespace Infrastructure.Services {
    public class SmtpEmailService(
        IConfiguracaoIntegracaoRepository integracaoRepo,
        IConfiguration configuration,
        ILogger<SmtpEmailService> logger) : IEmailService {

        public async Task<bool> SendAsync(string to, string subject, string body) {
            try {
                (string? smtpHost, int smtpPort, string? username, string? password, string? fromAddress, string? fromName) = await GetCredenciaisAsync();

                if (string.IsNullOrEmpty(username) || string.IsNullOrEmpty(password)) {
                    logger.LogWarning("SMTP nao configurado. E-mail para {To} nao enviado.", to);
                    return false;
                }

                var message = new MimeMessage();
                message.From.Add(new MailboxAddress(fromName, fromAddress));
                message.To.Add(MailboxAddress.Parse(to));
                message.Subject = subject;
                message.Body = new TextPart("html") { Text = body };

                using var client = new SmtpClient();
                await ConnectWithFallbackAsync(client, smtpHost, smtpPort);
                await client.AuthenticateAsync(username, password);
                await client.SendAsync(message);
                await client.DisconnectAsync(true);

                logger.LogInformation("E-mail enviado para {To}. Assunto: {Subject}", to, subject);
                return true;
            }
            catch (Exception ex) {
                logger.LogError(ex, "Erro ao enviar e-mail para {To}", to);
                return false;
            }
        }

        /// <summary>
        /// Credenciais vêm sempre das variáveis de ambiente (Smtp__*).
        /// O banco registra apenas o flag Ativo — se inativo, bloqueia o envio.
        /// </summary>
        private async Task ConnectWithFallbackAsync(SmtpClient client, string host, int port) {
            int fallback1 = int.TryParse(configuration["Smtp:PortFallback"],  out int f1) ? f1 : 587;
            int fallback2 = int.TryParse(configuration["Smtp:PortFallback2"], out int f2) ? f2 : 25;
            int[] portas = [port, fallback1, fallback2];

            Exception? ultimo = null;
            foreach (int p in portas) {
                try {
                    logger.LogInformation("SMTP tentando {Host}:{Port}...", host, p);
                    await client.ConnectAsync(host, p, SecureSocketOptions.Auto);
                    return;
                } catch (Exception ex) {
                    logger.LogWarning(ex, "SMTP porta {Port} falhou.", p);
                    ultimo = ex;
                }
            }
            throw new InvalidOperationException($"SMTP: todas as portas falharam ({string.Join(", ", portas)}).", ultimo);
        }

        private async Task<(string smtpHost, int smtpPort, string username, string password, string fromAddress, string fromName)> GetCredenciaisAsync() {
            ConfiguracaoIntegracao? dbConfig = await integracaoRepo.GetByTipoAsync(TipoIntegracao.Email);

            // Se o cliente desativou explicitamente a integração, não envia.
            if (dbConfig is { Ativo: false })
                return (string.Empty, 0, string.Empty, string.Empty, string.Empty, string.Empty);

            string? host = configuration["Smtp:Host"];
            string? username = configuration["Smtp:Username"];
            string? password = configuration["Smtp:Password"];
            string? fromAddress = configuration["Smtp:FromAddress"] ?? username;
            string? fromName = configuration["Smtp:FromName"] ?? "Prime Frota";
            int port = int.TryParse(configuration["Smtp:Port"], out int p) ? p : 587;

            return (host ?? "smtp.gmail.com", port, username ?? string.Empty, password ?? string.Empty, fromAddress ?? string.Empty, fromName);
        }
    }
}
