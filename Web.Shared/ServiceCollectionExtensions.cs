using Microsoft.Extensions.DependencyInjection;
using Web.Shared.Services.Api;
using Web.Shared.Services.Auth;
using Web.Shared.Services.Logging;

namespace Web.Shared {

    /// <summary>
    /// Centraliza o registro de todos os clientes HTTP da API Frota.
    /// Usado por Web (MAUI) e Web.Browser (Blazor Server).
    ///
    /// Pré-requisitos (registrar ANTES desta chamada):
    ///   - ISecureStorageService  (plataforma: SecureStorageService / BrowserStorageService)
    ///   - IClientLogger          (plataforma: ClientLogger / BrowserClientLogger)
    /// </summary>
    public static class ServiceCollectionExtensions {

        public static IServiceCollection AddFrotaHttpClients(this IServiceCollection services, string apiBaseUrl) {

            services.AddTransient<AuthorizationMessageHandler>();

            void Configure(HttpClient c) => c.BaseAddress = new Uri(apiBaseUrl);

            // Auth — sem handler (login não precisa de token)
            services.AddHttpClient<IAuthService, AuthService>(Configure);

            // API clients com Authorization handler
            services.AddHttpClient<IVeiculoApiService, VeiculoApiService>(Configure).AddHttpMessageHandler<AuthorizationMessageHandler>();
            services.AddHttpClient<IMotoristaApiService, MotoristaApiService>(Configure).AddHttpMessageHandler<AuthorizationMessageHandler>();
            services.AddHttpClient<IRelatorioApiService, RelatorioApiService>(Configure).AddHttpMessageHandler<AuthorizationMessageHandler>();
            services.AddHttpClient<IAbastecimentoApiService, AbastecimentoApiService>(Configure).AddHttpMessageHandler<AuthorizationMessageHandler>();
            services.AddHttpClient<IManutencaoApiService, ManutencaoApiService>(Configure).AddHttpMessageHandler<AuthorizationMessageHandler>();
            services.AddHttpClient<IViagemApiService, ViagemApiService>(Configure).AddHttpMessageHandler<AuthorizationMessageHandler>();
            services.AddHttpClient<IMultaApiService, MultaApiService>(Configure).AddHttpMessageHandler<AuthorizationMessageHandler>();
            services.AddHttpClient<IPneuApiService, PneuApiService>(Configure).AddHttpMessageHandler<AuthorizationMessageHandler>();
            services.AddHttpClient<IAgendamentoApiService, AgendamentoApiService>(Configure).AddHttpMessageHandler<AuthorizationMessageHandler>();
            services.AddHttpClient<IChecklistApiService, ChecklistApiService>(Configure).AddHttpMessageHandler<AuthorizationMessageHandler>();
            services.AddHttpClient<IAlertaApiService, AlertaApiService>(Configure).AddHttpMessageHandler<AuthorizationMessageHandler>();
            services.AddHttpClient<IExportApiService, ExportApiService>(Configure).AddHttpMessageHandler<AuthorizationMessageHandler>();
            services.AddHttpClient<IImportApiService, ImportApiService>(Configure).AddHttpMessageHandler<AuthorizationMessageHandler>();
            services.AddHttpClient<ICustoApiService, CustoApiService>(Configure).AddHttpMessageHandler<AuthorizationMessageHandler>();
            services.AddHttpClient<IRastreamentoApiService, RastreamentoApiService>(Configure).AddHttpMessageHandler<AuthorizationMessageHandler>();
            services.AddHttpClient<IScoreApiService, ScoreApiService>(Configure).AddHttpMessageHandler<AuthorizationMessageHandler>();
            services.AddHttpClient<IIntegracaoConfigApiService, IntegracaoConfigApiService>(Configure).AddHttpMessageHandler<AuthorizationMessageHandler>();
            services.AddHttpClient<IUsuarioApiService, UsuarioApiService>(Configure).AddHttpMessageHandler<AuthorizationMessageHandler>();
            services.AddHttpClient<IEmpresaApiService, EmpresaApiService>(Configure).AddHttpMessageHandler<AuthorizationMessageHandler>();
            services.AddHttpClient<IAdminApiService, AdminApiService>(Configure).AddHttpMessageHandler<AuthorizationMessageHandler>();
            services.AddHttpClient<IFipeApiService, FipeApiService>(Configure).AddHttpMessageHandler<AuthorizationMessageHandler>();
            services.AddHttpClient<IGeocodingApiService, GeocodingApiService>(Configure).AddHttpMessageHandler<AuthorizationMessageHandler>();
            services.AddHttpClient<IClimaApiService, ClimaApiService>(Configure).AddHttpMessageHandler<AuthorizationMessageHandler>();

            // Log shipper — envia erros ao servidor (requer token)
            services.AddHttpClient<IClientLogShipper, ClientLogShipper>(Configure).AddHttpMessageHandler<AuthorizationMessageHandler>();

            return services;
        }
    }
}
