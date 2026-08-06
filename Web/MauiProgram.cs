using System.Globalization;
using Microsoft.AspNetCore.Components.Authorization;
using Microsoft.Extensions.Logging;
using MudBlazor.Services;
using Web.Shared;
using Web.Shared.Services.Auth;
using Web.Shared.Services.Logging;    // IClientLogger, IClientLogShipper, ClientLogShipper
using Web.Services.Logging;           // ClientLogger (implementação MAUI)
using Web.Shared.Services.Notifications;
using Web.Shared.Services.Offline;    // IConnectivityService, ILocalCacheService, ISyncService, OfflineCapableService
using Web.Services.Offline;           // ConnectivityService, LocalCacheService, SyncService (MAUI)
using Web.Shared.Services.Realtime;   // ISignalRService
using Web.Services.Realtime;          // SignalRService (MAUI)
using Web.Shared.Services.Storage;    // ISecureStorageService
using Web.Services.Storage;           // SecureStorageService (MAUI)

namespace Web {

    public static class MauiProgram {
        public static MauiApp CreateMauiApp() {
            MauiAppBuilder builder = MauiApp.CreateBuilder();
            builder
                .UseMauiApp<App>()
                .ConfigureFonts(fonts => {
                    fonts.AddFont("OpenSans-Regular.ttf", "OpenSansRegular");
                });

            builder.Services.AddMauiBlazorWebView();

#if DEBUG
            builder.Services.AddBlazorWebViewDeveloperTools();
            builder.Logging.AddDebug();
#endif

            // MudBlazor
            builder.Services.AddMudServices();

            // Logging cliente (arquivo local + buffer em memória)
            builder.Services.AddSingleton<IClientLogger, ClientLogger>();

            // Storage
            builder.Services.AddSingleton<ISecureStorageService, SecureStorageService>();

            // Token persistence: no-op em MAUI (SecureStorage já persiste)
            builder.Services.AddSingleton<Web.Shared.Services.Auth.ITokenPersistenceService, Web.Shared.Services.Auth.NullTokenPersistenceService>();

            // Auth
            builder.Services.AddSingleton<CustomAuthenticationStateProvider>();
            builder.Services.AddSingleton<AuthenticationStateProvider>(sp =>
                sp.GetRequiredService<CustomAuthenticationStateProvider>());
            builder.Services.AddAuthorizationCore();

            // Base URL por plataforma.
            // HTTP é permitido somente em debug (emulador/simulador local).
            // DEPLOY: alterar ApiConstants.ProductionUrl em Web/ApiConstants.cs.
#if DEBUG
            string baseUrl = DeviceInfo.Platform == DevicePlatform.Android
                ? "http://10.0.2.2:5018"
                : "http://localhost:5018";
#else
            var baseUrl = ApiConstants.ProductionUrl;
#endif

            // Todos os clientes HTTP da API (centralizado em Web.Shared)
            builder.Services.AddFrotaHttpClients(baseUrl);

            // Offline services (MAUI-específico)
            builder.Services.AddSingleton<IConnectivityService, ConnectivityService>();
            builder.Services.AddSingleton<ILocalCacheService, LocalCacheService>();
            builder.Services.AddSingleton<OfflineCapableService>();
            builder.Services.AddHttpClient<ISyncService, SyncService>(c => c.BaseAddress = new Uri(baseUrl));

            // SignalR (real-time)
            builder.Services.AddSingleton<ISignalRService, SignalRService>();

            // Notifications
            builder.Services.AddSingleton<INotificationService, NotificationService>();

            // Cultura pt-BR
            var culture = new CultureInfo("pt-BR");
            CultureInfo.DefaultThreadCurrentCulture = culture;
            CultureInfo.DefaultThreadCurrentUICulture = culture;

            MauiApp app = builder.Build();

            // Captura exceções não tratadas globais e registra no ClientLogger.
            IClientLogger clientLogger = app.Services.GetRequiredService<IClientLogger>();

            AppDomain.CurrentDomain.UnhandledException += (_, e) => {
                var ex = e.ExceptionObject as Exception;
                clientLogger.LogError("AppDomain", $"Exceção não tratada (IsTerminating={e.IsTerminating}).", ex);
            };

            TaskScheduler.UnobservedTaskException += (_, e) => {
                clientLogger.LogError("TaskScheduler", "Task não observada lançou exceção.", e.Exception);
                e.SetObserved(); // impede que o processo seja encerrado
            };

            return app;
        }
    }
}
