using Web.Shared.Services.Offline;

namespace Web.Browser.Services {

    /// <summary>
    /// Implementação de IConnectivityService para Blazor Server.
    /// No browser, o cliente está sempre conectado ao servidor Blazor (SignalR).
    /// Offline mode não se aplica — retorna IsOnline = true sempre.
    /// </summary>
    public class BrowserConnectivityService : IConnectivityService {
        public bool IsOnline => true;

        // Evento nunca dispara no browser — conexão é gerenciada pelo Blazor internamente
#pragma warning disable CS0067
        public event Action<bool>? ConnectivityChanged;
#pragma warning restore CS0067
    }
}
