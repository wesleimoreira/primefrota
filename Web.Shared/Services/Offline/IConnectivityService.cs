namespace Web.Shared.Services.Offline {

    public interface IConnectivityService {
        bool IsOnline { get; }
        event Action<bool>? ConnectivityChanged;
    }
}
