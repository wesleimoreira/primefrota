using MailKit.Net.Smtp;
using MailKit.Security;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;
using MimeKit;

namespace API.Controllers {
    [ApiController]
    [Route("api/contato")]
    [AllowAnonymous]
    [EnableRateLimiting("fixed")]
    public class ContatoController(IConfiguration configuration, ILogger<ContatoController> logger) : ControllerBase {

        [HttpPost]
        public async Task<IActionResult> Post([FromBody] ContatoLeadRequest req) {
            if (string.IsNullOrWhiteSpace(req.Nome) ||
                string.IsNullOrWhiteSpace(req.Email) ||
                string.IsNullOrWhiteSpace(req.Telefone))
                return BadRequest("Campos obrigatórios não preenchidos.");

            logger.LogInformation("Novo lead Empresarial: {Nome} | {Email} | {Telefone} | {QtdVeiculos} veículos",
                req.Nome, req.Email, req.Telefone, req.QtdVeiculos);

            try {
                var host     = configuration["Smtp:Host"];
                var port     = int.TryParse(configuration["Smtp:Port"], out var portVal) ? portVal : 465;
                var user     = configuration["Smtp:Username"];
                var pass     = configuration["Smtp:Password"];
                var from     = configuration["Smtp:FromAddress"] ?? user;
                var fromName = configuration["Smtp:FromName"] ?? "Prime Frota";
                const string destino = "contato@primefrota.com.br";

                if (string.IsNullOrWhiteSpace(host) || string.IsNullOrWhiteSpace(user)) {
                    logger.LogWarning("SMTP não configurado — lead registrado apenas em log.");
                    return Ok();
                }

                var corpo = $"""
                    <h2 style="color:#1a73e8;">Novo lead — Plano Empresarial</h2>
                    <table cellpadding="8" style="border-collapse:collapse;font-family:sans-serif;">
                        <tr><td style="color:#5f6368;"><b>Nome</b></td><td>{req.Nome}</td></tr>
                        <tr><td style="color:#5f6368;"><b>E-mail</b></td><td>{req.Email}</td></tr>
                        <tr><td style="color:#5f6368;"><b>Telefone</b></td><td>{req.Telefone}</td></tr>
                        <tr><td style="color:#5f6368;"><b>Qtd. veículos</b></td><td>{req.QtdVeiculos}</td></tr>
                        <tr><td style="color:#5f6368;"><b>Mensagem</b></td><td>{req.Mensagem ?? "-"}</td></tr>
                    </table>
                    """;

                var message = new MimeMessage();
                message.From.Add(new MailboxAddress(fromName, from ?? user));
                message.To.Add(MailboxAddress.Parse(destino));
                message.ReplyTo.Add(new MailboxAddress(req.Nome, req.Email));
                message.Subject = $"[Lead] {req.Nome} — {req.QtdVeiculos} veículos";
                message.Body = new TextPart("html") { Text = corpo };

                using var client = new SmtpClient();
                int fallback1 = int.TryParse(configuration["Smtp:PortFallback"],  out int f1) ? f1 : 587;
                int fallback2 = int.TryParse(configuration["Smtp:PortFallback2"], out int f2) ? f2 : 25;
                int[] portas = [port, fallback1, fallback2];
                bool conectado = false;
                foreach (int p in portas) {
                    try {
                        logger.LogInformation("SMTP tentando {Host}:{Port}...", host, p);
                        await client.ConnectAsync(host, p, SecureSocketOptions.Auto);
                        conectado = true;
                        break;
                    } catch (Exception ex) {
                        logger.LogWarning(ex, "SMTP porta {Port} falhou.", p);
                    }
                }
                if (!conectado) throw new InvalidOperationException("SMTP: todas as portas falharam.");
                await client.AuthenticateAsync(user, pass);
                await client.SendAsync(message);
                await client.DisconnectAsync(true);

                logger.LogInformation("E-mail de lead enviado para {Destino}", destino);
            } catch (Exception ex) {
                logger.LogWarning(ex, "Falha ao enviar e-mail de lead. Lead registrado em log.");
            }

            return Ok();
        }
    }

    public record ContatoLeadRequest(
        string Nome,
        string Email,
        string Telefone,
        int QtdVeiculos,
        string? Mensagem
    );
}
