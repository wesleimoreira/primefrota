using Application.DTOs.GPS;

namespace Web.Shared.Services.Realtime {

    public interface ISignalRService : IAsyncDisposable {
        bool IsConnected { get; }
        event Action<PosicaoVeiculoDto>? OnPosicaoAtualizada;
        event Action<string>? OnAlertaRecebido;
        event Action<bool>? OnConnectionChanged;
        Task StartAsync();
        Task StopAsync();
    }
}
