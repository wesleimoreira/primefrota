using Application.DTOs.Integracoes;
using Application.Interfaces;
using Domain.Entities;
using Domain.Enums;
using Domain.Interfaces;
using Microsoft.Extensions.Logging;

namespace Application.Services {
    public class IntegracaoConfigService(IConfiguracaoIntegracaoRepository repository, ISmsService smsService, IEmailService emailService, ITenantService tenantService, ILogger<IntegracaoConfigService> logger) : IIntegracaoConfigService {
        public async Task<List<ConfiguracaoIntegracaoDto>> GetAllAsync() {
            IEnumerable<ConfiguracaoIntegracao> configs = await repository.GetAllAsync();
            return [.. configs.Select(MapToDto)];
        }

        public async Task<ConfiguracaoIntegracaoDto?> GetByTipoAsync(TipoIntegracao tipo) {
            ConfiguracaoIntegracao? config = await repository.GetByTipoAsync(tipo);
            return config != null ? MapToDto(config) : null;
        }

        public async Task SalvarAsync(SalvarIntegracaoDto dto) {
            try {
                ConfiguracaoIntegracao? existente = await repository.GetByTipoAsync(dto.Tipo);

                if (existente != null) {
                    existente.Atualizar(dto.Provedor, dto.Configuracoes, dto.Ativo);
                    await repository.AddOrUpdateAsync(existente);
                    logger.LogInformation("Integração {Tipo} atualizada. Ativo: {Ativo}", dto.Tipo, dto.Ativo);
                }
                else {
                    Guid empresaId = tenantService.GetEmpresaId() ?? throw new Domain.Exceptions.DomainException("Empresa não identificada.");
                    var novo = new ConfiguracaoIntegracao(empresaId, dto.Tipo, dto.Provedor, dto.Configuracoes, dto.Ativo);
                    await repository.AddOrUpdateAsync(novo);
                    logger.LogInformation("Integração {Tipo} criada. Ativo: {Ativo}", dto.Tipo, dto.Ativo);
                }
            }
            catch (Exception ex) {
                logger.LogError(ex, "Erro ao salvar integração {Tipo}", dto.Tipo);
                throw;
            }
        }

        public async Task<TesteIntegracaoResultDto> TestarConexaoAsync(TipoIntegracao tipo) {
            try {
                switch (tipo) {
                    case TipoIntegracao.Sms:
                        ConfiguracaoIntegracao? smsConfig = await repository.GetByTipoAsync(TipoIntegracao.Sms);
                        if (smsConfig == null || !smsConfig.Ativo) {
                            logger.LogWarning("Tentativa de testar SMS não configurado ou inativo");
                            return new TesteIntegracaoResultDto(false, "Integração SMS não configurada ou inativa.");
                        }

                        string telefone = smsConfig.GetConfig("TelefoneTeste") ?? "";
                        if (string.IsNullOrEmpty(telefone)) {
                            logger.LogWarning("Telefone de teste não informado para SMS");
                            return new TesteIntegracaoResultDto(false, "Informe um 'TelefoneTeste' nas configurações para testar.");
                        }

                        logger.LogInformation("Iniciando teste de SMS para telefone {Telefone}", telefone);
                        bool smsOk = await smsService.SendAsync(telefone, "Frota - Teste de integracao SMS. Se voce recebeu esta mensagem, a configuracao esta correta.");
                        if (smsOk) {
                            logger.LogInformation("Teste de SMS bem-sucedido");
                            return new TesteIntegracaoResultDto(true, "SMS de teste enviado com sucesso.");
                        }
                        else {
                            logger.LogWarning("Falha ao enviar SMS de teste");
                            return new TesteIntegracaoResultDto(false, "Falha ao enviar SMS. Verifique a ApiKey e se o saldo Mobizon é suficiente.");
                        }

                    case TipoIntegracao.Email:
                        ConfiguracaoIntegracao? emailConfig = await repository.GetByTipoAsync(TipoIntegracao.Email);
                        if (emailConfig == null || !emailConfig.Ativo) {
                            logger.LogWarning("Tentativa de testar Email não configurado ou inativo");
                            return new TesteIntegracaoResultDto(false, "Integração Email não configurada ou inativa.");
                        }

                        string emailTeste = emailConfig.GetConfig("EmailTeste") ?? emailConfig.GetConfig("FromAddress") ?? "";
                        if (string.IsNullOrEmpty(emailTeste)) {
                            logger.LogWarning("E-mail de teste não informado para Email");
                            return new TesteIntegracaoResultDto(false, "Informe um 'EmailTeste' ou 'FromAddress' nas configurações para testar.");
                        }

                        logger.LogInformation("Iniciando teste de Email para {Email}", emailTeste);
                        bool emailOk = await emailService.SendAsync(emailTeste, "Frota - Teste de Integracao",
                            "<h3>Teste de Integracao</h3><p>Se voce recebeu este email, a configuracao SMTP esta correta.</p>");
                        if (emailOk) {
                            logger.LogInformation("Teste de Email bem-sucedido");
                            return new TesteIntegracaoResultDto(true, "Email de teste enviado com sucesso.");
                        }
                        else {
                            logger.LogWarning("Falha ao enviar Email de teste");
                            return new TesteIntegracaoResultDto(false, "Falha ao enviar email. Verifique as credenciais SMTP e segurança da conta.");
                        }

                    case TipoIntegracao.Geocoding:
                    case TipoIntegracao.Fipe:
                    case TipoIntegracao.Clima:
                        logger.LogInformation("Teste solicitado para integração gratuita {Tipo}", tipo);
                        return new TesteIntegracaoResultDto(true, "Esta integração usa API gratuita e não requer teste de credenciais.");

                    default:
                        logger.LogWarning("Tipo de integração desconhecido: {Tipo}", tipo);
                        return new TesteIntegracaoResultDto(false, "Tipo de integração desconhecido.");
                }
            }
            catch (Exception ex) {
                logger.LogError(ex, "Erro ao testar integração {Tipo}", tipo);
                return new TesteIntegracaoResultDto(false, $"Erro ao testar: {ex.Message}");
            }
        }

        private static ConfiguracaoIntegracaoDto MapToDto(ConfiguracaoIntegracao c) => new(c.Id, c.Tipo, c.Provedor, c.Configuracoes, c.Ativo);
    }
}
