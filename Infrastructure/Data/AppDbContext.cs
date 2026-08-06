using System.Security.Claims;
using System.Text.Json;
using Application.Interfaces;
using Domain.Entities;
using Infrastructure.Identity;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.ChangeTracking;

namespace Infrastructure.Data {
    public class AppDbContext : IdentityDbContext<ApplicationUser> {
        private readonly Guid? _empresaId;
        private readonly IHttpContextAccessor _httpContextAccessor;

        // Entidades cujas operações de escrita são registradas no AuditLog.
        // Exclui alto volume (GPS, Abastecimento, Checklist) e infraestrutura (tokens, alertas).
        private static readonly HashSet<Type> _auditedTypes = [
            typeof(Veiculo),
            typeof(Motorista),
            typeof(Manutencao),
            typeof(Multa),
            typeof(Pneu),
            typeof(Viagem),
            typeof(AgendamentoManutencao),
            typeof(Empresa),
            typeof(Pagamento),
        ];

        // Propriedades ignoradas no diff de Alterado (metadados e valores sem interesse)
        private static readonly HashSet<string> _skipProperties = [
            "Id", "EmpresaId", "CreatedAt", "UpdatedAt",
        ];

        public DbSet<AuditLog> AuditLogs => Set<AuditLog>();
        public DbSet<Empresa> Empresas => Set<Empresa>();
        public DbSet<Pagamento> Pagamentos => Set<Pagamento>();
        public DbSet<Veiculo> Veiculos => Set<Veiculo>();
        public DbSet<Motorista> Motoristas => Set<Motorista>();
        public DbSet<Manutencao> Manutencoes => Set<Manutencao>();
        public DbSet<Abastecimento> Abastecimentos => Set<Abastecimento>();
        public DbSet<Multa> Multas => Set<Multa>();
        public DbSet<Viagem> Viagens => Set<Viagem>();
        public DbSet<Pneu> Pneus => Set<Pneu>();
        public DbSet<AgendamentoManutencao> AgendamentosManutencao => Set<AgendamentoManutencao>();
        public DbSet<Checklist> Checklists => Set<Checklist>();
        public DbSet<ChecklistResposta> ChecklistRespostas => Set<ChecklistResposta>();
        public DbSet<RefreshToken> RefreshTokens => Set<RefreshToken>();
        public DbSet<PasswordResetCode> PasswordResetCodes => Set<PasswordResetCode>();
        public DbSet<Alerta> Alertas => Set<Alerta>();
        public DbSet<PontoGPS> PontosGPS => Set<PontoGPS>();
        public DbSet<PontuacaoViagem> PontuacoesViagem => Set<PontuacaoViagem>();
        public DbSet<ConfiguracaoIntegracao> ConfiguracoesIntegracao => Set<ConfiguracaoIntegracao>();

        public AppDbContext(DbContextOptions<AppDbContext> options, ITenantService tenantService, IHttpContextAccessor httpContextAccessor) : base(options) {
            _empresaId = tenantService.GetEmpresaId();
            _httpContextAccessor = httpContextAccessor;
        }

        // Intercepta todo SaveChanges e injeta entradas de auditoria antes do commit.
        // Tudo vai na mesma transação — se o save falhar, o audit também não é gravado.
        public override async Task<int> SaveChangesAsync(CancellationToken cancellationToken = default) {
            List<AuditLog> auditEntries = CollectAuditEntries();
            if (auditEntries.Count > 0)
                AuditLogs.AddRange(auditEntries);
            return await base.SaveChangesAsync(cancellationToken);
        }

        private List<AuditLog> CollectAuditEntries() {
            ClaimsPrincipal? user = _httpContextAccessor.HttpContext?.User;
            string? userId = user?.FindFirst("sub")?.Value;
            string? userEmail = user?.FindFirst("email")?.Value;

            var entries = new List<AuditLog>();

            foreach (EntityEntry entry in ChangeTracker.Entries()) {
                if (!_auditedTypes.Contains(entry.Entity.GetType())) continue;
                if (entry.State is not (EntityState.Added or EntityState.Modified or EntityState.Deleted)) continue;

                Guid entityId = entry.CurrentValues["Id"] is Guid id ? id : Guid.Empty;

                string acao = entry.State switch {
                    EntityState.Added => "Criado",
                    EntityState.Modified => "Alterado",
                    EntityState.Deleted => "Excluído",
                    _ => "Desconhecido"
                };

                string? detalhes = null;
                if (entry.State == EntityState.Modified) {
                    var changes = entry.Properties
                        .Where(p => p.IsModified && !_skipProperties.Contains(p.Metadata.Name))
                        .Select(p => new {
                            Campo = p.Metadata.Name,
                            Antes = p.OriginalValue?.ToString(),
                            Depois = p.CurrentValue?.ToString()
                        })
                        .ToList();

                    if (changes.Count > 0)
                        detalhes = JsonSerializer.Serialize(changes);
                }

                entries.Add(new AuditLog(_empresaId, userId, userEmail, entry.Entity.GetType().Name, entityId, acao, detalhes));
            }

            return entries;
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder) {
            base.OnModelCreating(modelBuilder);
            modelBuilder.ApplyConfigurationsFromAssembly(typeof(AppDbContext).Assembly);

            // Global Query Filters — tenant isolation by EmpresaId
            // When _empresaId is null (seeding / unauthenticated requests), the filter is bypassed
            modelBuilder.Entity<AuditLog>().HasQueryFilter(a => _empresaId == null || a.EmpresaId == _empresaId);
            modelBuilder.Entity<Veiculo>().HasQueryFilter(e => _empresaId == null || e.EmpresaId == _empresaId);
            modelBuilder.Entity<Motorista>().HasQueryFilter(e => _empresaId == null || e.EmpresaId == _empresaId);
            modelBuilder.Entity<Viagem>().HasQueryFilter(e => _empresaId == null || e.EmpresaId == _empresaId);
            modelBuilder.Entity<Manutencao>().HasQueryFilter(e => _empresaId == null || e.EmpresaId == _empresaId);
            modelBuilder.Entity<Abastecimento>().HasQueryFilter(e => _empresaId == null || e.EmpresaId == _empresaId);
            modelBuilder.Entity<Multa>().HasQueryFilter(e => _empresaId == null || e.EmpresaId == _empresaId);
            modelBuilder.Entity<Pneu>().HasQueryFilter(e => _empresaId == null || e.EmpresaId == _empresaId);
            modelBuilder.Entity<AgendamentoManutencao>().HasQueryFilter(e => _empresaId == null || e.EmpresaId == _empresaId);
            modelBuilder.Entity<Checklist>().HasQueryFilter(e => _empresaId == null || e.EmpresaId == _empresaId);
            modelBuilder.Entity<ChecklistResposta>().HasQueryFilter(r => _empresaId == null || r.Checklist.EmpresaId == _empresaId);
            modelBuilder.Entity<Alerta>().HasQueryFilter(e => _empresaId == null || e.EmpresaId == _empresaId);
            modelBuilder.Entity<PontoGPS>().HasQueryFilter(e => _empresaId == null || e.EmpresaId == _empresaId);
            modelBuilder.Entity<PontuacaoViagem>().HasQueryFilter(e => _empresaId == null || e.EmpresaId == _empresaId);
            modelBuilder.Entity<ConfiguracaoIntegracao>().HasQueryFilter(e => _empresaId == null || e.EmpresaId == _empresaId);
            modelBuilder.Entity<Pagamento>().HasQueryFilter(e => _empresaId == null || e.EmpresaId == _empresaId);
        }
    }
}
