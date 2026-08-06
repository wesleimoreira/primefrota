using System.Text;
using Application.Interfaces;
using Application.Interfaces.External;
using Application.Services;
using Domain.Interfaces;
using Infrastructure.Data;
using Infrastructure.HttpClients;
using Infrastructure.Identity;
using Infrastructure.Repositories;
using Infrastructure.Services;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Primitives;
using Microsoft.IdentityModel.Tokens;

namespace Infrastructure {
    public static class DependencyInjection {
        public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration) {
            services.AddDbContext<AppDbContext>(options => options.UseNpgsql(configuration.GetConnectionString("DefaultConnection")));

            services.AddScoped<IVeiculoRepository, VeiculoRepository>();
            services.AddScoped<IMotoristaRepository, MotoristaRepository>();
            services.AddScoped<IManutencaoRepository, ManutencaoRepository>();
            services.AddScoped<IAbastecimentoRepository, AbastecimentoRepository>();
            services.AddScoped<IMultaRepository, MultaRepository>();

            services.AddScoped<IVeiculoService, VeiculoService>();
            services.AddScoped<IMotoristaService, MotoristaService>();
            services.AddScoped<IManutencaoService, ManutencaoService>();
            services.AddScoped<IAbastecimentoService, AbastecimentoService>();
            services.AddScoped<IMultaService, MultaService>();

            services.AddScoped<IViagemRepository, ViagemRepository>();
            services.AddScoped<IViagemService, ViagemService>();

            services.AddScoped<IFrotaQueryRepository, DapperFrotaQueryRepository>();
            services.AddScoped<IRelatorioService, RelatorioService>();
            services.AddScoped<ICustoService, CustoService>();

            services.AddScoped<IPneuRepository, PneuRepository>();
            services.AddScoped<IPneuService, PneuService>();

            services.AddScoped<IAgendamentoManutencaoRepository, AgendamentoManutencaoRepository>();
            services.AddScoped<IAgendamentoManutencaoService, AgendamentoManutencaoService>();

            services.AddScoped<IChecklistRepository, ChecklistRepository>();
            services.AddScoped<IChecklistService, ChecklistService>();

            services.AddHttpClient<ISmsService, MobizonSmsService>();
            services.AddScoped<IEmailService, SmtpEmailService>();

            services.AddScoped<IAlertaRepository, AlertaRepository>();
            services.AddScoped<IAlertaService, AlertaService>();

            services.AddKeyedScoped<IExportService, ExcelExportService>("excel");
            services.AddKeyedScoped<IExportService, PdfExportService>("pdf");
            services.AddScoped<IImportService, ImportService>();

            services.AddScoped<IPontoGPSRepository, PontoGPSRepository>();
            services.AddScoped<IRastreamentoService, RastreamentoService>();

            services.AddHttpClient<IGeocodingService, NominatimGeocodingService>();
            services.AddHttpClient<IFipeService, FipeApiService>();
            services.AddHttpClient<IClimaService, OpenMeteoClimaService>();

            services.AddScoped<IPontuacaoViagemRepository, PontuacaoViagemRepository>();
            services.AddScoped<IScoreService, ScoreService>();

            services.AddScoped<IConfiguracaoIntegracaoRepository, ConfiguracaoIntegracaoRepository>();
            services.AddScoped<IIntegracaoConfigService, IntegracaoConfigService>();

            services.AddScoped<IUsuarioService, UsuarioService>();
            services.AddScoped<IEmpresaService, EmpresaService>();
            services.AddScoped<ITenantService, TenantService>();
            services.AddScoped<IAdminService, AdminService>();
            services.AddScoped<IPixService, PixService>();

            services.AddHttpContextAccessor();

            return services;
        }

        public static IServiceCollection AddIdentityAndJwt(this IServiceCollection services, IConfiguration configuration) {
            // Password policy + Lockout
            services.AddIdentity<ApplicationUser, IdentityRole>(options => {
                // Password policy
                options.Password.RequiredLength = 8;
                options.Password.RequireDigit = true;
                options.Password.RequireLowercase = true;
                options.Password.RequireUppercase = true;
                options.Password.RequireNonAlphanumeric = true;

                // Lockout (brute-force protection)
                options.Lockout.DefaultLockoutTimeSpan = TimeSpan.FromMinutes(5);
                options.Lockout.MaxFailedAccessAttempts = 5;
                options.Lockout.AllowedForNewUsers = true;

                // User
                options.User.RequireUniqueEmail = true;
            })
            .AddEntityFrameworkStores<AppDbContext>()
            .AddDefaultTokenProviders();

            string? jwtKey = configuration["Jwt:Key"];

            if (string.IsNullOrEmpty(jwtKey) || jwtKey.Length < 32) {
                throw new InvalidOperationException("JWT Key não configurada ou muito curta. Configure 'Jwt:Key' com pelo menos 32 caracteres via variável de ambiente ou user-secrets.");
            }

            services.AddAuthentication(options => {
                options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
                options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
            })
            .AddJwtBearer(options => {
                // Desativa o remapeamento automático de claims curtos ("role", "email", "sub")
                // para os tipos longos de ClaimTypes. Sem isso, RoleClaimType = "role" não funciona
                // porque o middleware converte "role" → ClaimTypes.Role antes da autorização.
                options.MapInboundClaims = false;

                options.TokenValidationParameters = new TokenValidationParameters {
                    ValidateIssuer = true,
                    ValidateAudience = true,
                    ValidateLifetime = true,
                    ValidateIssuerSigningKey = true,
                    ClockSkew = TimeSpan.FromMinutes(1),
                    ValidIssuer = configuration["Jwt:Issuer"]!,
                    ValidAudience = configuration["Jwt:Audience"]!,
                    IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtKey)),
                    RoleClaimType = "role",
                    NameClaimType = "email"
                };

                // SignalR via WebSocket não suporta headers HTTP customizados no handshake.
                // O cliente envia o token como query param ?access_token=...
                // Este handler extrai o token desse parâmetro para os hubs SignalR.
                options.Events = new JwtBearerEvents {
                    OnMessageReceived = context => {
                        StringValues accessToken = context.Request.Query["access_token"];
                        PathString path = context.HttpContext.Request.Path;
                        if (!string.IsNullOrEmpty(accessToken) &&
                            (path.StartsWithSegments("/hubs/rastreamento") ||
                                path.StartsWithSegments("/hubs/alertas"))) {
                            context.Token = accessToken;
                        }
                        return Task.CompletedTask;
                    }
                };
            });

            return services;
        }
    }
}
