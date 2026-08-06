using Application.DTOs.GPS;
using Microsoft.AspNetCore.SignalR.Client;
using Web.Shared.Services.Realtime;
using Web.Shared.Services.Storage;

namespace Web.Services.Realtime {

    public class SignalRService : ISignalRService {
        private HubConnection? _rastreamentoHub;
        private HubConnection? _alertaHub;
        private readonly string _baseUrl;
        private readonly ISecureStorageService _storage;

        public bool IsConnected => _rastreamentoHub?.State == HubConnectionState.Connected;
        public event Action<PosicaoVeiculoDto>? OnPosicaoAtualizada;
        public event Action<string>? OnAlertaRecebido;
        public event Action<bool>? OnConnectionChanged;

        public SignalRService(ISecureStorageService storage) {
            _storage = storage;
#if DEBUG
            _baseUrl = DeviceInfo.Platform == DevicePlatform.Android
                ? "http://10.0.2.2:5018"
                : "http://localhost:5018";
#else
            _baseUrl = ApiConstants.ProductionUrl;
#endif
        }

        public async Task StartAsync() {
            var token = await _storage.GetAsync("auth_token");
            if (string.IsNullOrEmpty(token)) return;

            _rastreamentoHub = new HubConnectionBuilder()
                .WithUrl($"{_baseUrl}/hubs/rastreamento", options => {
                    options.AccessTokenProvider = () => Task.FromResult<string?>(token);
                })
                .WithAutomaticReconnect()
                .Build();

            _rastreamentoHub.On<PosicaoVeiculoDto>("AtualizarPosicaoVeiculo", posicao => {
                OnPosicaoAtualizada?.Invoke(posicao);
            });

            _rastreamentoHub.Reconnected += _ => {
                OnConnectionChanged?.Invoke(true);
                return Task.CompletedTask;
            };

            _rastreamentoHub.Closed += _ => {
                OnConnectionChanged?.Invoke(false);
                return Task.CompletedTask;
            };

            _alertaHub = new HubConnectionBuilder()
                .WithUrl($"{_baseUrl}/hubs/alertas", options => {
                    options.AccessTokenProvider = () => Task.FromResult<string?>(token);
                })
                .WithAutomaticReconnect()
                .Build();

            _alertaHub.On<string>("ReceberAlerta", mensagem => {
                OnAlertaRecebido?.Invoke(mensagem);
            });

            try {
                await Task.WhenAll(
                    _rastreamentoHub.StartAsync(),
                    _alertaHub.StartAsync());
                OnConnectionChanged?.Invoke(true);
            }
            catch {
                OnConnectionChanged?.Invoke(false);
            }
        }

        public async Task StopAsync() {
            if (_rastreamentoHub != null) await _rastreamentoHub.DisposeAsync();
            if (_alertaHub != null) await _alertaHub.DisposeAsync();
            _rastreamentoHub = null;
            _alertaHub = null;
        }

        public async ValueTask DisposeAsync() {
            await StopAsync();
        }
    }
}
