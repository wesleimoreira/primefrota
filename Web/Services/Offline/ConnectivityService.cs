using Web.Shared.Services.Offline;

namespace Web.Services.Offline {

    public class ConnectivityService : IConnectivityService, IDisposable {
        public bool IsOnline => Connectivity.Current.NetworkAccess == NetworkAccess.Internet;

        public event Action<bool>? ConnectivityChanged;

        public ConnectivityService() {
            Connectivity.Current.ConnectivityChanged += OnConnectivityChanged;
        }

        private void OnConnectivityChanged(object? sender, ConnectivityChangedEventArgs e) {
            ConnectivityChanged?.Invoke(e.NetworkAccess == NetworkAccess.Internet);
        }

        public void Dispose() {
            Connectivity.Current.ConnectivityChanged -= OnConnectivityChanged;
        }
    }
}
