using Microsoft.AspNetCore.Components.Authorization;
using Microsoft.AspNetCore.HttpOverrides;
using MudBlazor.Services;
using Web.Browser.Services;
using Web.Shared;
using Web.Shared.Routing;
using Web.Shared.Services.Auth;
using Web.Shared.Services.Logging;
using Web.Shared.Services.Notifications;
using Web.Shared.Services.Offline;
using Web.Shared.Services.Realtime;
using Web.Shared.Services.Storage;

WebApplicationBuilder builder = WebApplication.CreateBuilder(args);

// --- 1. Infraestrutura Blazor ---
builder.Services.AddRazorComponents()
    .AddInteractiveServerComponents(options => {
        options.DetailedErrors = builder.Environment.IsDevelopment();
    });

builder.Services.AddMudServices();

// Nginx Forwarding — configurado uma única vez aqui
builder.Services.Configure<ForwardedHeadersOptions>(options => {
    options.ForwardedHeaders = ForwardedHeaders.XForwardedFor | ForwardedHeaders.XForwardedProto;
    options.KnownIPNetworks.Clear();
    options.KnownProxies.Clear();
});

// --- 2. Segurança e Estado (Scoped para Blazor Server) ---
builder.Services.AddScoped<ISecureStorageService, BrowserStorageService>();
builder.Services.AddScoped<Web.Shared.Services.Auth.ITokenPersistenceService, BrowserTokenPersistenceService>();
builder.Services.AddScoped<CustomAuthenticationStateProvider>();
builder.Services.AddScoped<AuthenticationStateProvider>(sp => sp.GetRequiredService<CustomAuthenticationStateProvider>());

builder.Services.AddScoped<CircuitIdAccessor>();

builder.Services.AddAuthentication(Microsoft.AspNetCore.Authentication.Cookies.CookieAuthenticationDefaults.AuthenticationScheme)
    .AddCookie(options => {
        options.Events.OnRedirectToLogin = ctx => {
            ctx.Response.StatusCode = StatusCodes.Status401Unauthorized;
            return Task.CompletedTask;
        };
    });

builder.Services.AddAuthorization();

// --- 3. Clientes HTTP ---
string apiBaseUrl = builder.Configuration["Api:BaseUrl"] ?? "http://localhost:5000";
builder.Services.AddFrotaHttpClients(apiBaseUrl);

// --- 4. Serviços de Apoio ---
builder.Services.AddSingleton<IClientLogger, BrowserClientLogger>();
builder.Services.AddScoped<IConnectivityService, BrowserConnectivityService>();
builder.Services.AddScoped<ILocalCacheService, BrowserLocalCacheService>();
builder.Services.AddScoped<ISyncService, BrowserSyncService>();
builder.Services.AddScoped<OfflineCapableService>();
builder.Services.AddScoped<ISignalRService, BrowserSignalRService>();
builder.Services.AddSingleton<INotificationService, NotificationService>();

// Informa ao Router do Blazor quais assemblies extras varrer (ex: LandingPage no Web.Browser)
builder.Services.AddSingleton<IRouteAssemblyProvider, BrowserRouteAssemblyProvider>();

builder.Services.AddHealthChecks();

WebApplication app = builder.Build();

// --- 5. Pipeline HTTP ---

// Deve ser o PRIMEIRO middleware — processa X-Forwarded-For e X-Forwarded-Proto do nginx
app.UseForwardedHeaders(new ForwardedHeadersOptions {
    ForwardedHeaders = ForwardedHeaders.XForwardedFor | ForwardedHeaders.XForwardedProto
});

// Cultura pt-BR
string[] supportedCultures = ["pt-BR"];
RequestLocalizationOptions localizationOptions = new RequestLocalizationOptions()
    .SetDefaultCulture(supportedCultures[0])
    .AddSupportedCultures(supportedCultures)
    .AddSupportedUICultures(supportedCultures);
app.UseRequestLocalization(localizationOptions);

if (!app.Environment.IsDevelopment()) {
    app.UseExceptionHandler("/Error", createScopeForErrors: true);
    // UseHsts() removido — o nginx já envia o header Strict-Transport-Security
    // Manter aqui causaria header duplicado na resposta
}

var mimeProvider = new Microsoft.AspNetCore.StaticFiles.FileExtensionContentTypeProvider();
mimeProvider.Mappings[".apk"] = "application/vnd.android.package-archive";
mimeProvider.Mappings[".zip"] = "application/zip";
app.UseStaticFiles(new StaticFileOptions { ContentTypeProvider = mimeProvider });
app.UseAuthentication();
app.UseAuthorization();
app.UseAntiforgery();

app.MapRazorComponents<Web.Browser.App>()
    .AddInteractiveServerRenderMode()
    .AddAdditionalAssemblies(typeof(Web.Shared.Components.Routes).Assembly)
    .AllowAnonymous();

app.MapHealthChecks("/health");

app.Run();
