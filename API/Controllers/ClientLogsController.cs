using API.DTOs;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace API.Controllers {
    [ApiController]
    [Route("api/clientlogs")]
    [Authorize]
    public class ClientLogsController(ILogger<ClientLogsController> serverLogger) : ControllerBase {

        [HttpPost]
        public IActionResult Post([FromBody] ClientLogBatchDto batch) {
            string userId = User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value ?? "unknown";

            foreach (ClientLogEntryDto entry in batch.Entries ?? []) {
                LogLevel level = entry.Level?.ToUpperInvariant() switch {
                    "ERROR"   => LogLevel.Error,
                    "WARNING" => LogLevel.Warning,
                    _         => LogLevel.Information,
                };

                serverLogger.Log(level,
                    "[ClientLog] user={UserId} platform={Platform} [{Context}] {Message}{StackTrace}",
                    userId, batch.Platform ?? "unknown", entry.Context, entry.Message,
                    entry.StackTrace is null ? "" : $"\n{entry.StackTrace}");
            }

            return Ok();
        }
    }
}
