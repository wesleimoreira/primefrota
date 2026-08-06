using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.SignalR;

namespace API.Hubs {
    [Authorize]
    public class RastreamentoHub : Hub {
        public async Task SubscribeToVehicle(string veiculoId) {
            await Groups.AddToGroupAsync(Context.ConnectionId, $"veiculo_{veiculoId}");
        }

        public async Task UnsubscribeFromVehicle(string veiculoId) {
            await Groups.RemoveFromGroupAsync(Context.ConnectionId, $"veiculo_{veiculoId}");
        }
    }
}
