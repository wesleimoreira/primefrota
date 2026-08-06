using System.Net.Http.Json;
using System.Text.Json;
using Web.Shared.Models;

namespace Web.Shared.Extensions {

    public static class HttpResponseExtensions {

        public static async Task<ApiResult> ToApiResultAsync(this HttpResponseMessage response) {
            if (response.IsSuccessStatusCode) return ApiResult.Ok();
            return ApiResult.Fail(await ReadErrorAsync(response));
        }

        public static async Task<ApiResult<T>> ToApiResultAsync<T>(this HttpResponseMessage response) {
            if (response.IsSuccessStatusCode) {
                var data = await response.Content.ReadFromJsonAsync<T>();
                return ApiResult<T>.Ok(data!);
            }
            return ApiResult<T>.Fail(await ReadErrorAsync(response));
        }

        private static async Task<string> ReadErrorAsync(HttpResponseMessage response) {
            try {
                var body = await response.Content.ReadAsStringAsync();
                var json = JsonDocument.Parse(body);

                // Formato do ExceptionMiddleware: { "error": "mensagem" }
                if (json.RootElement.TryGetProperty("error", out var errorProp))
                    return errorProp.GetString() ?? "Erro desconhecido.";

                // Formato ProblemDetails (ASP.NET Core [ApiController] validation):
                // { "title": "...", "errors": { "Campo": ["mensagem"] } }
                if (json.RootElement.TryGetProperty("errors", out var errorsProp) && errorsProp.ValueKind == JsonValueKind.Object) {
                    var msgs = new List<string>();
                    foreach (var field in errorsProp.EnumerateObject()) {
                        if (field.Value.ValueKind == JsonValueKind.Array) {
                            foreach (var msg in field.Value.EnumerateArray()) {
                                var s = msg.GetString();
                                if (!string.IsNullOrWhiteSpace(s)) msgs.Add(s);
                            }
                        }
                    }
                    if (msgs.Count > 0) return string.Join(" | ", msgs);
                }

                if (json.RootElement.TryGetProperty("title", out var titleProp))
                    return titleProp.GetString() ?? "Erro desconhecido.";
            }
            catch { }
            return "Erro desconhecido.";
        }
    }
}
