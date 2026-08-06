using Web.Shared.Services.Offline;

namespace Web.Browser.Services {

    public class BrowserSyncService : ISyncService {
        public int PendingCount => 0;
        public bool IsSyncing => false;
#pragma warning disable CS0067 // Event is never used — required by ISyncService
        public event Action? SyncStateChanged;
#pragma warning restore CS0067
        public Task SyncAsync() => Task.CompletedTask;
    }
}
