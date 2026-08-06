using Microsoft.AspNetCore.Components.Server.Circuits;

namespace Web.Browser.Services {

    /// <summary>
    /// CircuitHandler que propaga o ID do circuito atual via AsyncLocal ANTES de cada
    /// mensagem de circuito.
    ///
    /// BrowserStorageService (Singleton) usa CurrentCircuitId como chave do store,
    /// garantindo isolamento multi-usuário sem dependência de escopo de DI.
    /// </summary>
    public class CircuitIdAccessor : CircuitHandler {

        public static readonly AsyncLocal<string?> CurrentCircuitId = new();

        public override Task OnConnectionUpAsync(Circuit circuit, CancellationToken cancellationToken) {
            CurrentCircuitId.Value = circuit.Id;
            return base.OnConnectionUpAsync(circuit, cancellationToken);
        }

        public override Task OnCircuitClosedAsync(Circuit circuit, CancellationToken cancellationToken) {
            BrowserStorageService.RemoveCircuit(circuit.Id);
            return base.OnCircuitClosedAsync(circuit, cancellationToken);
        }
    }
}
