using Microsoft.JSInterop;
using Web.Shared.Services.Auth;
using Web.Shared.Services.Storage;

namespace Web.Browser.Services {

    /// <summary>
    /// Persiste tokens JWT no localStorage do browser via IJSRuntime.
    /// Scoped (por circuito). Restaura tokens na inicialização do circuito
    /// para que o usuário permaneça logado após recarregar a página.
    /// 
    /// SINCRONIZAÇÃO ENTRE ABAS: 
    /// - Quando um token é persistido em uma aba, todas as outras abas verão a mudança
    ///   através do localStorage (que é compartilhado entre abas do mesmo domínio).
    /// - Cada circuito (aba) restaura os tokens do localStorage ao iniciar.
    /// </summary>
    public class BrowserTokenPersistenceService(IJSRuntime js, ISecureStorageService storage) : ITokenPersistenceService {

        private readonly IJSRuntime _js = js;
        private readonly ISecureStorageService _storage = storage;

        public async Task RestoreTokensAsync() {
            try {
                // ✅ Restaurar tokens do localStorage do browser para a memória deste circuito
                string? at = await _js.InvokeAsync<string?>("localStorage.getItem", "frota_at");
                if (string.IsNullOrEmpty(at)) return;

                string? rt = await _js.InvokeAsync<string?>("localStorage.getItem", "frota_rt");
                await _storage.SetAsync("auth_token", at);
                if (!string.IsNullOrEmpty(rt))
                    await _storage.SetAsync("refresh_token", rt);
            }
            catch {
                // JS não disponível (prerender ou circuito ainda não conectado)
            }
        }

        public async Task PersistTokensAsync(string accessToken, string? refreshToken) {
            try {
                // ✅ Persistir no localStorage para ser sincronizado entre abas
                await _js.InvokeVoidAsync("localStorage.setItem", "frota_at", accessToken);
                if (!string.IsNullOrEmpty(refreshToken))
                    await _js.InvokeVoidAsync("localStorage.setItem", "frota_rt", refreshToken);
            }
            catch { }
        }

        public async Task ClearTokensAsync() {
            try {
                // ✅ Limpar do localStorage para deslogar em todas as abas
                await _js.InvokeVoidAsync("localStorage.removeItem", "frota_at");
                await _js.InvokeVoidAsync("localStorage.removeItem", "frota_rt");
            }
            catch { }
        }
    }
}

