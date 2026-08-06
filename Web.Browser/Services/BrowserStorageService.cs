using System.Collections.Concurrent;
using Web.Shared.Services.Storage;

namespace Web.Browser.Services {

    /// <summary>
    /// Implementação Singleton de ISecureStorageService para Blazor Server.
    ///
    /// Usa CircuitIdAccessor.CurrentCircuitId (AsyncLocal setado pelo CircuitHandler
    /// ANTES de cada mensagem de circuito) como chave de isolamento por usuário.
    ///
    /// Isso garante que AuthorizationMessageHandler (resolvido pelo IHttpClientFactory
    /// em escopo separado) acesse os tokens do circuito correto, pois a cadeia de
    /// await propaga o AsyncLocal do CircuitHandler até SendAsync.
    /// </summary>
    public sealed class BrowserStorageService : ISecureStorageService {

        private static readonly ConcurrentDictionary<string, ConcurrentDictionary<string, string>> _store = new();

        private static string CircuitId => CircuitIdAccessor.CurrentCircuitId.Value ?? "no-circuit";

        private ConcurrentDictionary<string, string> GetStore() => _store.GetOrAdd(CircuitId, _ => new ConcurrentDictionary<string, string>());

        public Task<string?> GetAsync(string key) {
            GetStore().TryGetValue(key, out var value);
            return Task.FromResult<string?>(value);
        }

        public Task SetAsync(string key, string value) {
            GetStore()[key] = value;
            return Task.CompletedTask;
        }

        public void Remove(string key) {
            GetStore().TryRemove(key, out _);
        }

        internal static void RemoveCircuit(string circuitId) {
            _store.TryRemove(circuitId, out _);
        }
    }
}
