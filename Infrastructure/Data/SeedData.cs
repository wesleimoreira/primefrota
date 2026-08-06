using Domain.Entities;
using Domain.Enums;
using Infrastructure.Identity;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace Infrastructure.Data {
    public static class SeedData {
        public static async Task InitializeAsync(IServiceProvider serviceProvider) {
            using IServiceScope scope = serviceProvider.CreateScope();
            IServiceProvider services = scope.ServiceProvider;

            // Seed roles
            RoleManager<IdentityRole> roleManager = services.GetRequiredService<RoleManager<IdentityRole>>();
            string[] roles = ["Admin", "Administrativo", "Motorista"];

            foreach (string role in roles) {
                if (!await roleManager.RoleExistsAsync(role))
                    await roleManager.CreateAsync(new IdentityRole(role));
            }

            AppDbContext context = services.GetRequiredService<AppDbContext>();
            IConfiguration configuration = services.GetRequiredService<IConfiguration>();
            string? adminEmail = configuration["SeedAdmin:Email"];
            string? adminPassword = configuration["SeedAdmin:Password"];
            UserManager<ApplicationUser> userManager = services.GetRequiredService<UserManager<ApplicationUser>>();

            // Seed demo Empresa
            // Prioridade: usa a empresa do seed admin (se já existe) para garantir que
            // a empresa correta seja atualizada quando houver múltiplas empresas no banco.
            Empresa empresa;
            Empresa? empresaExistente = null;

            if (!string.IsNullOrEmpty(adminEmail)) {
                ApplicationUser? adminUser = await userManager.FindByEmailAsync(adminEmail);
                if (adminUser != null && adminUser.EmpresaId != Guid.Empty) {
                    empresaExistente = await context.Empresas.IgnoreQueryFilters().FirstOrDefaultAsync(e => e.Id == adminUser.EmpresaId);
                }
            }

            // Fallback: primeira empresa cadastrada (instalação nova sem admin ainda)
            empresaExistente ??= await context.Empresas.IgnoreQueryFilters().OrderBy(e => e.CreatedAt).FirstOrDefaultAsync();

            if (empresaExistente != null) {
                empresa = empresaExistente;
            }
            else {
                empresa = new Empresa("Frota Demo Ltda", "Frota Demo", "11444777000161", "demo@frota.com.br");
                context.Empresas.Add(empresa);
                await context.SaveChangesAsync();
            }

            // Empresa de desenvolvimento sempre mantém plano Profissional com longa validade.
            // Usa ExecuteUpdateAsync para garantir persistência sem depender do change tracker.
            await context.Empresas.IgnoreQueryFilters()
                .Where(e => e.Id == empresa.Id && (e.Plano != TipoPlano.Profissional || e.DataVencimentoPlano < DateTime.UtcNow.AddMonths(1)))
                .ExecuteUpdateAsync(s => s
                    .SetProperty(e => e.Plano, TipoPlano.Profissional)
                    .SetProperty(e => e.DataVencimentoPlano, DateTime.UtcNow.AddYears(10))
                    .SetProperty(e => e.Status, StatusEmpresa.Ativa)
                    .SetProperty(e => e.UpdatedAt, (DateTime?)DateTime.UtcNow));

            if (!string.IsNullOrEmpty(adminEmail) && !string.IsNullOrEmpty(adminPassword)) {
                ApplicationUser? existingAdmin = await userManager.FindByEmailAsync(adminEmail);
                if (existingAdmin == null) {
                    var admin = new ApplicationUser {
                        UserName = adminEmail,
                        Email = adminEmail,
                        EmailConfirmed = true,
                        Nome = "Administrador",
                        Ativo = true,
                        EmpresaId = empresa.Id
                    };

                    IdentityResult result = await userManager.CreateAsync(admin, adminPassword);
                    if (result.Succeeded)
                        await userManager.AddToRoleAsync(admin, "Admin");
                }
                else if (existingAdmin.EmpresaId == Guid.Empty) {
                    existingAdmin.EmpresaId = empresa.Id;
                    await userManager.UpdateAsync(existingAdmin);
                }
            }

            Guid empresaId = empresa.Id;

            // Se existir dados antigos sem EmpresaId (migração), vincula à empresa demo
            if (context.Motoristas.IgnoreQueryFilters().Any(m => m.EmpresaId == Guid.Empty)) {
                await context.Motoristas.IgnoreQueryFilters().Where(m => m.EmpresaId == Guid.Empty).ExecuteUpdateAsync(s => s.SetProperty(m => m.EmpresaId, empresaId));
                await context.Veiculos.IgnoreQueryFilters().Where(v => v.EmpresaId == Guid.Empty).ExecuteUpdateAsync(s => s.SetProperty(v => v.EmpresaId, empresaId));
                await context.Viagens.IgnoreQueryFilters().Where(v => v.EmpresaId == Guid.Empty).ExecuteUpdateAsync(s => s.SetProperty(v => v.EmpresaId, empresaId));
                await context.Manutencoes.IgnoreQueryFilters().Where(m => m.EmpresaId == Guid.Empty).ExecuteUpdateAsync(s => s.SetProperty(m => m.EmpresaId, empresaId));
                await context.Abastecimentos.IgnoreQueryFilters().Where(a => a.EmpresaId == Guid.Empty).ExecuteUpdateAsync(s => s.SetProperty(a => a.EmpresaId, empresaId));
                await context.Multas.IgnoreQueryFilters().Where(m => m.EmpresaId == Guid.Empty).ExecuteUpdateAsync(s => s.SetProperty(m => m.EmpresaId, empresaId));
                await context.Pneus.IgnoreQueryFilters().Where(p => p.EmpresaId == Guid.Empty).ExecuteUpdateAsync(s => s.SetProperty(p => p.EmpresaId, empresaId));
                await context.AgendamentosManutencao.IgnoreQueryFilters().Where(a => a.EmpresaId == Guid.Empty).ExecuteUpdateAsync(s => s.SetProperty(a => a.EmpresaId, empresaId));
                await context.Checklists.IgnoreQueryFilters().Where(c => c.EmpresaId == Guid.Empty).ExecuteUpdateAsync(s => s.SetProperty(c => c.EmpresaId, empresaId));
                await context.Alertas.IgnoreQueryFilters().Where(a => a.EmpresaId == Guid.Empty).ExecuteUpdateAsync(s => s.SetProperty(a => a.EmpresaId, empresaId));
                return;
            }

            // Skip se dados demo já existem para esta empresa
            if (context.Motoristas.IgnoreQueryFilters().Any(m => m.EmpresaId == empresaId))
                return;

            // === MOTORISTAS ===
            DateTime cnh3anos = DateTime.Today.AddYears(3);
            var motorista1 = new Motorista(empresaId, "João Silva", "12345678901", "11999990001", "joao@email.com", cnh3anos, CategoriaCNH.E);
            var motorista2 = new Motorista(empresaId, "Maria Santos", "98765432100", "11999990002", "maria@email.com", cnh3anos, CategoriaCNH.E);
            var motorista3 = new Motorista(empresaId, "Carlos Oliveira", "55566677788", "11999990003", "carlos@email.com", DateTime.Today.AddDays(20), CategoriaCNH.C);

            context.Motoristas.AddRange(motorista1, motorista2, motorista3);

            // === VEÍCULOS ===
            DateTime docs6m = DateTime.Today.AddMonths(6);
            DateTime docs1y = DateTime.Today.AddYears(1);

            var veiculo1 = new Veiculo(empresaId, "Toyota", "Corolla", 2022, "ABC1D23", TipoCombustivel.Flex, CategoriaCNH.B);
            veiculo1.AtualizarDocumentos(docs1y, docs1y, docs6m);
            for (int km = 9000; km <= 45000; km += 9000) veiculo1.AtualizarQuilometragem(km);

            var veiculo2 = new Veiculo(empresaId, "Volkswagen", "Gol", 2021, "XYZ4A56", TipoCombustivel.Flex, CategoriaCNH.B);
            veiculo2.AtualizarDocumentos(docs6m, docs6m, docs6m);
            for (int km = 9000; km <= 72000; km += 9000) veiculo2.AtualizarQuilometragem(km);

            var veiculo3 = new Veiculo(empresaId, "Ford", "Ranger", 2023, "DEF5G78", TipoCombustivel.Diesel, CategoriaCNH.C);
            veiculo3.AtualizarDocumentos(docs1y, docs1y, docs1y);
            for (int km = 9000; km <= 27000; km += 9000) veiculo3.AtualizarQuilometragem(km);

            var veiculo4 = new Veiculo(empresaId, "Fiat", "Uno", 2019, "GHI9J01", TipoCombustivel.Gasolina, CategoriaCNH.B);
            veiculo4.AtualizarDocumentos(DateTime.Today.AddDays(15), DateTime.Today.AddDays(-10), docs6m);
            for (int km = 9000; km <= 90000; km += 9000) veiculo4.AtualizarQuilometragem(km);
            veiculo4.AtualizarQuilometragem(95000);

            context.Veiculos.AddRange(veiculo1, veiculo2, veiculo3, veiculo4);
            await context.SaveChangesAsync();

            // === VIAGENS ===
            var viagem1 = new Viagem(empresaId, veiculo1.Id, motorista1.Id, "São Paulo, SP", "Campinas, SP",
                DateTime.Today.AddMonths(-3), 35000);
            viagem1.Finalizar(DateTime.Today.AddMonths(-3).AddHours(3), 35300);

            var viagem2 = new Viagem(empresaId, veiculo1.Id, motorista1.Id, "São Paulo, SP", "Santos, SP",
                DateTime.Today.AddMonths(-2), 40000);
            viagem2.Finalizar(DateTime.Today.AddMonths(-2).AddHours(2), 40120);

            var viagem3 = new Viagem(empresaId, veiculo1.Id, motorista2.Id, "São Paulo, SP", "Guarulhos, SP",
                DateTime.Today.AddDays(-7), 44800);
            viagem3.Finalizar(DateTime.Today.AddDays(-7).AddHours(1), 44900);

            var viagem4 = new Viagem(empresaId, veiculo2.Id, motorista2.Id, "Curitiba, PR", "Londrina, PR",
                DateTime.Today.AddMonths(-2), 65000);
            viagem4.Finalizar(DateTime.Today.AddMonths(-2).AddHours(4), 65400);

            var viagem5 = new Viagem(empresaId, veiculo2.Id, motorista2.Id, "Curitiba, PR", "Maringá, PR",
                DateTime.Today.AddDays(-14), 70000);
            viagem5.Finalizar(DateTime.Today.AddDays(-14).AddHours(5), 70600);

            var viagem6 = new Viagem(empresaId, veiculo2.Id, motorista1.Id, "Curitiba, PR", "Florianópolis, SC",
                DateTime.Today.AddHours(-4), 71800);

            var viagem7 = new Viagem(empresaId, veiculo3.Id, motorista3.Id, "Porto Alegre, RS", "Caxias do Sul, RS",
                DateTime.Today.AddMonths(-1), 20000);
            viagem7.Finalizar(DateTime.Today.AddMonths(-1).AddHours(2), 20250);

            context.Viagens.AddRange(viagem1, viagem2, viagem3, viagem4, viagem5, viagem6, viagem7);

            // === MANUTENÇÕES ===
            var man1 = new Manutencao(empresaId, veiculo1.Id, "Troca de óleo e filtro de óleo e ar completa",
                DateTime.Today.AddMonths(-5), 350m, TipoManutencao.Preventiva);
            man1.Finalizar(DateTime.Today.AddMonths(-5).AddDays(1), 380m);

            var man2 = new Manutencao(empresaId, veiculo2.Id, "Revisão geral dos 70.000 km completa",
                DateTime.Today.AddMonths(-2), 1200m, TipoManutencao.Preventiva);
            man2.Finalizar(DateTime.Today.AddMonths(-2).AddDays(2), 1350m);

            var man3 = new Manutencao(empresaId, veiculo3.Id, "Troca de filtros diesel e fluido de freio",
                DateTime.Today.AddMonths(-1), 450m, TipoManutencao.Preventiva);
            man3.Finalizar(DateTime.Today.AddMonths(-1).AddDays(1), 420m);

            var man4 = new Manutencao(empresaId, veiculo4.Id, "Substituição de pastilhas e discos de freio dianteiro",
                DateTime.Today.AddDays(-3), 800m, TipoManutencao.Corretiva);
            veiculo4.EnviarParaManutencao();

            context.Manutencoes.AddRange(man1, man2, man3, man4);

            // === ABASTECIMENTOS ===
            context.Abastecimentos.AddRange(
                new Abastecimento(empresaId, veiculo1.Id, motorista1.Id, DateTime.Today.AddMonths(-3).AddDays(-1), 45m, 202.50m, 35000, TipoCombustivel.Flex),
                new Abastecimento(empresaId, veiculo1.Id, motorista1.Id, DateTime.Today.AddMonths(-2).AddDays(-1), 42m, 189m, 40000, TipoCombustivel.Flex),
                new Abastecimento(empresaId, veiculo1.Id, motorista2.Id, DateTime.Today.AddDays(-8), 38m, 171m, 44800, TipoCombustivel.Flex),
                new Abastecimento(empresaId, veiculo2.Id, motorista2.Id, DateTime.Today.AddMonths(-2).AddDays(-1), 50m, 225m, 65000, TipoCombustivel.Flex),
                new Abastecimento(empresaId, veiculo2.Id, motorista2.Id, DateTime.Today.AddDays(-15), 48m, 216m, 70000, TipoCombustivel.Flex),
                new Abastecimento(empresaId, veiculo3.Id, motorista3.Id, DateTime.Today.AddMonths(-1).AddDays(-1), 65m, 357.50m, 20000, TipoCombustivel.Diesel),
                new Abastecimento(empresaId, veiculo3.Id, motorista3.Id, DateTime.Today.AddDays(-5), 60m, 330m, 26500, TipoCombustivel.Diesel)
            );

            // === MULTAS ===
            var multa1 = new Multa(empresaId, veiculo1.Id, motorista1.Id, DateTime.Today.AddMonths(-5),
                "Excesso de velocidade em via expressa", "Marginal Tietê, SP", 293.47m, 5);
            multa1.Pagar();

            var multa2 = new Multa(empresaId, veiculo2.Id, motorista2.Id, DateTime.Today.AddMonths(-2),
                "Uso de celular ao volante", "Av. das Torres, Curitiba, PR", 195.23m, 5);

            var multa3 = new Multa(empresaId, veiculo3.Id, motorista3.Id, DateTime.Today.AddMonths(-1),
                "Avanço de sinal vermelho na via", "RS-122, Caxias do Sul, RS", 293.47m, 7);

            context.Multas.AddRange(multa1, multa2, multa3);

            // === PNEUS ===
            var pneu1 = new Pneu(empresaId, "Michelin", "Primacy 4 205/55 R16", 60000);
            pneu1.Instalar(veiculo1.Id, "Dianteiro Esquerdo", 20000);
            var pneu2 = new Pneu(empresaId, "Michelin", "Primacy 4 205/55 R16", 60000);
            pneu2.Instalar(veiculo1.Id, "Dianteiro Direito", 20000);
            var pneu3 = new Pneu(empresaId, "Michelin", "Primacy 4 205/55 R16", 60000);
            pneu3.Instalar(veiculo1.Id, "Traseiro Esquerdo", 20000);
            var pneu4 = new Pneu(empresaId, "Michelin", "Primacy 4 205/55 R16", 60000);
            pneu4.Instalar(veiculo1.Id, "Traseiro Direito", 20000);

            var pneu5 = new Pneu(empresaId, "Bridgestone", "Ecopia EP150 185/70 R14", 50000);
            pneu5.Instalar(veiculo2.Id, "Dianteiro Esquerdo", 30000);
            var pneu6 = new Pneu(empresaId, "Bridgestone", "Ecopia EP150 185/70 R14", 50000);
            pneu6.Instalar(veiculo2.Id, "Dianteiro Direito", 30000);
            var pneu7 = new Pneu(empresaId, "Bridgestone", "Ecopia EP150 185/70 R14", 50000);
            pneu7.Instalar(veiculo2.Id, "Traseiro Esquerdo", 30000);
            var pneu8 = new Pneu(empresaId, "Bridgestone", "Ecopia EP150 185/70 R14", 50000);
            pneu8.Instalar(veiculo2.Id, "Traseiro Direito", 30000);

            var pneu9 = new Pneu(empresaId, "Pirelli", "Scorpion ATR 265/65 R17", 80000);
            pneu9.Instalar(veiculo3.Id, "Dianteiro Esquerdo", 5000);
            var pneu10 = new Pneu(empresaId, "Pirelli", "Scorpion ATR 265/65 R17", 80000);
            pneu10.Instalar(veiculo3.Id, "Dianteiro Direito", 5000);
            var pneu11 = new Pneu(empresaId, "Pirelli", "Scorpion ATR 265/65 R17", 80000);
            pneu11.Instalar(veiculo3.Id, "Traseiro Esquerdo", 5000);
            var pneu12 = new Pneu(empresaId, "Pirelli", "Scorpion ATR 265/65 R17", 80000);
            pneu12.Instalar(veiculo3.Id, "Traseiro Direito", 5000);

            var pneu13 = new Pneu(empresaId, "Goodyear", "EfficientGrip Performance 205/55 R16", 55000);
            var pneu14 = new Pneu(empresaId, "Continental", "ContiEcoContact 175/65 R14", 45000);

            context.Pneus.AddRange(pneu1, pneu2, pneu3, pneu4, pneu5, pneu6, pneu7, pneu8,
                pneu9, pneu10, pneu11, pneu12, pneu13, pneu14);

            // === AGENDAMENTOS DE MANUTENÇÃO ===
            var ag1 = new AgendamentoManutencao(empresaId, veiculo1.Id, "Troca de óleo e filtros", TipoManutencao.Preventiva, 5000, 180);
            ag1.RegistrarExecucao(40000, DateTime.Today.AddMonths(-5));

            var ag2 = new AgendamentoManutencao(empresaId, veiculo2.Id, "Revisão geral", TipoManutencao.Preventiva, 10000, 365);
            ag2.RegistrarExecucao(70000, DateTime.Today.AddMonths(-2));

            var ag3 = new AgendamentoManutencao(empresaId, veiculo3.Id, "Troca de filtro de diesel", TipoManutencao.Preventiva, 15000, null);
            ag3.RegistrarExecucao(20000, DateTime.Today.AddMonths(-1));

            var ag4 = new AgendamentoManutencao(empresaId, veiculo1.Id, "Rodízio de pneus", TipoManutencao.Preventiva, 10000, null);

            context.AgendamentosManutencao.AddRange(ag1, ag2, ag3, ag4);

            // === CHECKLISTS ===
            var checklist1 = new Checklist(empresaId, veiculo1.Id, motorista1.Id, viagem1.Id, TipoChecklist.Saida, DateTime.Today.AddMonths(-3));
            checklist1.AdicionarResposta(new ChecklistResposta("Freios", true));
            checklist1.AdicionarResposta(new ChecklistResposta("Pneus", true));
            checklist1.AdicionarResposta(new ChecklistResposta("Luzes", true));
            checklist1.AdicionarResposta(new ChecklistResposta("Óleo", true));
            checklist1.AdicionarResposta(new ChecklistResposta("Água do Radiador", true));
            checklist1.AdicionarResposta(new ChecklistResposta("Documentos", true));
            checklist1.AdicionarResposta(new ChecklistResposta("Extintor", true));
            checklist1.AdicionarResposta(new ChecklistResposta("Triângulo", true));
            checklist1.AdicionarResposta(new ChecklistResposta("Macaco", true));
            checklist1.AdicionarResposta(new ChecklistResposta("Cinto de Segurança", true));

            var checklist2 = new Checklist(empresaId, veiculo2.Id, motorista2.Id, viagem4.Id, TipoChecklist.Saida, DateTime.Today.AddMonths(-2));
            checklist2.AdicionarResposta(new ChecklistResposta("Freios", true));
            checklist2.AdicionarResposta(new ChecklistResposta("Pneus", false, "Pneu traseiro direito com pressão baixa"));
            checklist2.AdicionarResposta(new ChecklistResposta("Luzes", true));
            checklist2.AdicionarResposta(new ChecklistResposta("Óleo", true));
            checklist2.AdicionarResposta(new ChecklistResposta("Água do Radiador", true));
            checklist2.AdicionarResposta(new ChecklistResposta("Documentos", true));
            checklist2.AdicionarResposta(new ChecklistResposta("Extintor", false, "Extintor com prazo de validade vencido"));
            checklist2.AdicionarResposta(new ChecklistResposta("Triângulo", true));
            checklist2.AdicionarResposta(new ChecklistResposta("Macaco", true));
            checklist2.AdicionarResposta(new ChecklistResposta("Cinto de Segurança", true));

            var checklist3 = new Checklist(empresaId, veiculo3.Id, motorista3.Id, viagem7.Id, TipoChecklist.Retorno, DateTime.Today.AddMonths(-1).AddHours(3));
            checklist3.AdicionarResposta(new ChecklistResposta("Freios", true));
            checklist3.AdicionarResposta(new ChecklistResposta("Pneus", true));
            checklist3.AdicionarResposta(new ChecklistResposta("Luzes", true));
            checklist3.AdicionarResposta(new ChecklistResposta("Óleo", true));
            checklist3.AdicionarResposta(new ChecklistResposta("Água do Radiador", false, "Nível de água do radiador abaixo do mínimo"));
            checklist3.AdicionarResposta(new ChecklistResposta("Documentos", true));
            checklist3.AdicionarResposta(new ChecklistResposta("Extintor", true));
            checklist3.AdicionarResposta(new ChecklistResposta("Triângulo", true));
            checklist3.AdicionarResposta(new ChecklistResposta("Macaco", true));
            checklist3.AdicionarResposta(new ChecklistResposta("Cinto de Segurança", true));

            context.Checklists.AddRange(checklist1, checklist2, checklist3);

            // === ALERTAS ===
            var alerta1 = new Alerta(empresaId, TipoAlerta.DocumentoVencendo, GravidadeAlerta.Atencao, "IPVA do Fiat Uno (GHI9J01) vence em 15 dias", veiculo4.Id);

            var alerta2 = new Alerta(empresaId, TipoAlerta.DocumentoVencendo, GravidadeAlerta.Critico, "Licenciamento do Fiat Uno (GHI9J01) está vencido há 10 dias", veiculo4.Id);
            alerta2.MarcarComoNotificado();

            var alerta3 = new Alerta(empresaId, TipoAlerta.ManutencaoVencida, GravidadeAlerta.Atencao, "Revisão geral do VW Gol (XYZ4A56) venceu por quilometragem", veiculo2.Id);

            var alerta4 = new Alerta(empresaId, TipoAlerta.CNHVencendo, GravidadeAlerta.Atencao, "CNH de Carlos Oliveira vence em 20 dias", null, motorista3.Id);

            var alerta5 = new Alerta(empresaId, TipoAlerta.PneuDesgastado, GravidadeAlerta.Atencao, "Pneus do VW Gol (XYZ4A56) atingiram 80% da vida útil estimada", veiculo2.Id);
            alerta5.MarcarComoLido();

            context.Alertas.AddRange(alerta1, alerta2, alerta3, alerta4, alerta5);

            await context.SaveChangesAsync();
        }
    }
}
