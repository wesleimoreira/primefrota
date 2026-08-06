namespace Web.Shared.Services.Offline {

    public interface ISyncService {
        int PendingCount { get; }
        bool IsSyncing { get; }
        event Action? SyncStateChanged;
        Task SyncAsync();
    }
}
