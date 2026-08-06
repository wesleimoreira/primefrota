using API.Hubs;
using Application.DTOs.Alertas;
using Application.Interfaces;
using Domain.Entities;
using Domain.Enums;
using Domain.Interfaces;
using Microsoft.AspNetCore.SignalR;
using Microsoft.EntityFrameworkCore;

namespace API.BackgroundServices {
    public class AlertaBackgroundService(
        IServiceScopeFactory scopeFactory,
        IHubContext<AlertaHub> hubContext,
        IConfiguration configuration,
        ILogger<AlertaBackgroundService> logger) : BackgroundService {
        private readonly IServiceScopeFactory _scopeFactory = scopeFactory;
        private readonly IHubContext<AlertaHub> _hubContext = hubContext;
        private readonly ILogger<AlertaBackgroundService> _logger = logger;
        private readonly int _intervaloHoras = int.TryParse(configuration["Alertas:IntervaloHoras"], out var h) ? h : 24;
        private readonly int _diasAntecedenciaDocumentos = int.TryParse(configuration["Alertas:DiasAntecedenciaDocumentos"], out var d) ? d : 30;
        private readonly int _diasAntecedenciaCNH = int.TryParse(configuration["Alertas:DiasAntecedenciaCNH"], out var c) ? c : 30;
        private readonly string _emailAdmin = configuration["Alertas:EmailAdmin"] ?? string.Empty;

        protected override async Task ExecuteAsync(CancellationToken stoppingToken) {
            _logger.LogInformation("AlertaBackgroundService iniciado. Intervalo: {Horas}h", _intervaloHoras);

            while (!stoppingToken.IsCancellationRequested) {
                try {
                    await VerificarAlertasAsync(stoppingToken);
                }
                catch (Exception ex) {
                    _logger.LogError(ex, "Erro ao verificar alertas");
                }

                await Task.Delay(TimeSpan.FromHours(_intervaloHoras), stoppingToken);
            }
        }

        private async Task VerificarAlertasAsync(CancellationToken ct) {
            _logger.LogInformation("Iniciando verificação de alertas...");

            using IServiceScope scope = _scopeFactory.CreateScope();
            IAlertaRepository alertaRepo = scope.ServiceProvider.GetRequiredService<IAlertaRepository>();
            IVeiculoRepository veiculoRepo = scope.ServiceProvider.GetRequiredService<IVeiculoRepository>();
            IMotoristaRepository motoristaRepo = scope.ServiceProvider.GetRequiredService<IMotoristaRepository>();
            IPneuRepository pneuRepo = scope.ServiceProvider.GetRequiredService<IPneuRepository>();
            IAgendamentoManutencaoRepository agendamentoRepo = scope.ServiceProvider.GetRequiredService<IAgendamentoManutencaoRepository>();
            IEmailService emailService = scope.ServiceProvider.GetRequiredService<IEmailService>();
            ISmsService smsService = scope.ServiceProvider.GetRequiredService<ISmsService>();

            var alertasCriados = new List<AlertaResponseDto>();

            // 1. Documentos de veículos
            IEnumerable<Veiculo> veiculos = await veiculoRepo.GetAllAsync();
            foreach (Veiculo? veiculo in veiculos.Where(v => v.Status == StatusVeiculo.Ativo)) {
                await VerificarDocumentosVeiculo(veiculo, alertaRepo, alertasCriados);
                await VerificarAgendamentos(veiculo, agendamentoRepo, alertaRepo, alertasCriados);
                await VerificarPneus(veiculo, pneuRepo, alertaRepo, alertasCriados);
            }

            // 2. CNH de motoristas
            IEnumerable<Motorista> motoristas = await motoristaRepo.GetAllAsync();
            foreach (Motorista? motorista in motoristas.Where(m => m.Status == StatusMotorista.Ativo)) {
                await VerificarCNH(motorista, alertaRepo, smsService, alertasCriados);
            }

            await alertaRepo.SaveChangesAsync();

            // 3. Suspensão automática por vencimento de plano (grace period de 10 dias)
            await SuspenderEmpresasVencidasAsync(scope, ct);

            // Push via SignalR
            foreach (AlertaResponseDto dto in alertasCriados) {
                await _hubContext.Clients.All.SendAsync("NovoAlerta", dto, ct);
            }

            // Email resumo ao admin
            if (alertasCriados.Count > 0 && !string.IsNullOrEmpty(_emailAdmin)) {
                string resumo = string.Join("<br/>", alertasCriados.Select(a => $"[{a.Gravidade}] {a.Mensagem}"));
                await emailService.SendAsync(
                    _emailAdmin,
                    $"Frota - {alertasCriados.Count} novo(s) alerta(s)",
                    $"<h3>Alertas detectados</h3><p>{resumo}</p>");
            }

            _logger.LogInformation("Verificação concluída. {Count} alerta(s) criado(s)", alertasCriados.Count);
        }

        private async Task VerificarDocumentosVeiculo(Veiculo veiculo, IAlertaRepository repo,
            List<AlertaResponseDto> criados) {
            (string Nome, DateTime? Vencimento)[] docs = new[]
            {
                (Nome: "IPVA", Vencimento: veiculo.VencimentoIPVA),
                (Nome: "Licenciamento", Vencimento: veiculo.VencimentoLicenciamento),
                (Nome: "Seguro", Vencimento: veiculo.VencimentoSeguro)
            };

            foreach ((string Nome, DateTime? Vencimento) in docs) {
                if (Vencimento == null) continue;

                var diasRestantes = (Vencimento.Value - DateTime.Today).Days;

                if (diasRestantes > _diasAntecedenciaDocumentos) continue;

                if (await repo.ExisteAlertaPendenteAsync(TipoAlerta.DocumentoVencendo, veiculo.Id, null))
                    continue;

                GravidadeAlerta gravidade = diasRestantes <= 0 ? GravidadeAlerta.Critico : GravidadeAlerta.Atencao;
                string mensagem = diasRestantes <= 0
                    ? $"Veículo {veiculo.Placa} - {Nome} VENCIDO"
                    : $"Veículo {veiculo.Placa} - {Nome} vence em {diasRestantes} dias";

                var alerta = new Alerta(veiculo.EmpresaId, TipoAlerta.DocumentoVencendo, gravidade, mensagem, veiculoId: veiculo.Id);
                await repo.AddAsync(alerta);
                criados.Add(ToDto(alerta));
            }
        }

        private async Task VerificarAgendamentos(Veiculo veiculo, IAgendamentoManutencaoRepository agendamentoRepo,
            IAlertaRepository alertaRepo, List<AlertaResponseDto> criados) {
            IEnumerable<AgendamentoManutencao> agendamentos = await agendamentoRepo.GetByVeiculoIdAsync(veiculo.Id);
            foreach (AgendamentoManutencao? ag in agendamentos.Where(a => a.Ativo && a.EstaVencido(veiculo.Quilometragem))) {
                if (await alertaRepo.ExisteAlertaPendenteAsync(TipoAlerta.ManutencaoVencida, veiculo.Id, null))
                    continue;

                var alerta = new Alerta(
                    veiculo.EmpresaId,
                    TipoAlerta.ManutencaoVencida,
                    GravidadeAlerta.Atencao,
                    $"Veículo {veiculo.Placa} - Manutenção vencida: {ag.Descricao}",
                    veiculoId: veiculo.Id);

                await alertaRepo.AddAsync(alerta);
                criados.Add(ToDto(alerta));
            }
        }

        private async Task VerificarPneus(Veiculo veiculo, IPneuRepository pneuRepo,
            IAlertaRepository alertaRepo, List<AlertaResponseDto> criados) {
            IEnumerable<Pneu> pneus = await pneuRepo.GetByVeiculoIdAsync(veiculo.Id);
            foreach (Pneu? pneu in pneus.Where(p => p.Status == StatusPneu.EmUso && p.AlertaDesgaste(veiculo.Quilometragem))) {
                if (await alertaRepo.ExisteAlertaPendenteAsync(TipoAlerta.PneuDesgastado, veiculo.Id, null))
                    continue;

                decimal percentual = pneu.PercentualVidaUtil(veiculo.Quilometragem);
                var alerta = new Alerta(
                    veiculo.EmpresaId,
                    TipoAlerta.PneuDesgastado,
                    GravidadeAlerta.Atencao,
                    $"Veículo {veiculo.Placa} - Pneu {pneu.Posicao} ({pneu.Marca} {pneu.Modelo}) com {percentual}% de desgaste",
                    veiculoId: veiculo.Id);

                await alertaRepo.AddAsync(alerta);
                criados.Add(ToDto(alerta));
            }
        }

        private async Task VerificarCNH(Motorista motorista, IAlertaRepository alertaRepo,
            ISmsService smsService, List<AlertaResponseDto> criados) {
            int diasRestantes = (motorista.ValidadeCNH - DateTime.Today).Days;

            if (diasRestantes > _diasAntecedenciaCNH) return;

            if (await alertaRepo.ExisteAlertaPendenteAsync(TipoAlerta.CNHVencendo, null, motorista.Id))
                return;

            GravidadeAlerta gravidade = diasRestantes <= 7 ? GravidadeAlerta.Critico : GravidadeAlerta.Atencao;
            string mensagem = diasRestantes <= 0
                ? $"Motorista {motorista.Nome} - CNH VENCIDA"
                : $"Motorista {motorista.Nome} - CNH vence em {diasRestantes} dias";

            var alerta = new Alerta(motorista.EmpresaId, TipoAlerta.CNHVencendo, gravidade, mensagem, motoristaId: motorista.Id);
            await alertaRepo.AddAsync(alerta);
            criados.Add(ToDto(alerta));

            await smsService.SendAsync(
                motorista.Telefone,
                diasRestantes <= 0
                    ? "Frota - Sua CNH está VENCIDA. Providencie a renovação."
                    : $"Frota - Sua CNH vence em {diasRestantes} dias. Providencie a renovação.");
        }

        private async Task SuspenderEmpresasVencidasAsync(IServiceScope scope, CancellationToken ct) {
            var dbContext = scope.ServiceProvider.GetRequiredService<Infrastructure.Data.AppDbContext>();
            DateTime limite = DateTime.UtcNow.AddDays(-10);

            List<Domain.Entities.Empresa> vencidas = await dbContext.Empresas
                .IgnoreQueryFilters()
                .Where(e => e.Status == StatusEmpresa.Ativa && e.DataVencimentoPlano < limite)
                .ToListAsync(ct);

            foreach (var empresa in vencidas) {
                empresa.Suspender();
                _logger.LogInformation("Empresa {Id} ({Nome}) suspensa por vencimento de plano.", empresa.Id, empresa.Nome);
            }

            if (vencidas.Count > 0)
                await dbContext.SaveChangesAsync(ct);
        }

        private static AlertaResponseDto ToDto(Alerta a) => new(
            a.Id, a.VeiculoId, a.MotoristaId,
            a.Tipo.ToString(), a.Gravidade.ToString(),
            a.Mensagem, a.Lido, a.NotificadoEm,
            a.CreatedAt, a.UpdatedAt
        );
    }
}
