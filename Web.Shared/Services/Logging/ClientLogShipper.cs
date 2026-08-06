using System.Net.Http.Json;

namespace Web.Shared.Services.Logging {
    public sealed class ClientLogShipper(HttpClient http, IClientLogger logger) : IClientLogShipper {

        public async Task ShipAsync() {
            var errors = logger.GetRecentLogs()
                .Where(e => e.Level == ClientLogLevel.Error)
                .TakeLast(50)
                .ToList();

            if (errors.Count == 0) return;

            var payload = new {
                platform = Environment.OSVersion.Platform.ToString(),
                entries  = errors.Select(e => new {
                    timestamp  = e.Timestamp,
                    level      = e.Level.ToString(),
                    context    = e.Context,
                    message    = e.Message,
                    stackTrace = e.StackTrace,
                }).ToList(),
            };

            try {
                await http.PostAsJsonAsync("api/clientlogs", payload);
            }
            catch {
                // Falha silenciosa â€” logging nunca deve derrubar a app
            }
        }
    }
}
