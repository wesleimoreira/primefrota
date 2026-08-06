using System.Collections.Concurrent;
using Web.Shared.Services.Logging;

namespace Web.Browser.Services {

    /// <summary>
    /// ImplementaÃ§Ã£o de IClientLogger para Blazor Server.
    /// Grava logs no diretÃ³rio de execuÃ§Ã£o do servidor (compatÃ­vel com Linux/Docker).
    /// </summary>
    public sealed class BrowserClientLogger : IClientLogger {
        private const int MaxMemoryEntries = 300;

        private readonly ConcurrentQueue<ClientLogEntry> _buffer = new();
        private readonly string _logFilePath;
        private readonly SemaphoreSlim _fileLock = new(1, 1);

        public string LogFilePath => _logFilePath;

        public BrowserClientLogger() {
            string logsDir = Path.Combine(AppContext.BaseDirectory, "logs");
            Directory.CreateDirectory(logsDir);
            _logFilePath = Path.Combine(logsDir, $"frota-browser-{DateTime.Today:yyyyMMdd}.log");
        }

        public void LogInfo(string context, string message) => Write(ClientLogLevel.Info, context, message, null);

        public void LogWarning(string context, string message) => Write(ClientLogLevel.Warning, context, message, null);

        public void LogError(string context, string message, Exception? ex = null) => Write(ClientLogLevel.Error, context, message, ex);

        public IReadOnlyList<ClientLogEntry> GetRecentLogs() => [.. _buffer];

        private void Write(ClientLogLevel level, string context, string message, Exception? ex) {
            var entry = new ClientLogEntry(DateTime.Now, level, context, message, ex is null ? null : $"{ex.GetType().Name}: {ex.Message}\n{ex.StackTrace}");

            _buffer.Enqueue(entry);

            while (_buffer.Count > MaxMemoryEntries) _buffer.TryDequeue(out _);

            _ = WriteToFileAsync(entry);
        }

        private async Task WriteToFileAsync(ClientLogEntry entry) {
            string line = FormatLine(entry);
            await _fileLock.WaitAsync();
            try {
                await File.AppendAllTextAsync(_logFilePath, line);
            }
            catch { }
            finally {
                _fileLock.Release();
            }
        }

        private static string FormatLine(ClientLogEntry e) {
            string level = e.Level.ToString().ToUpperInvariant()[..3];
            string line = $"[{e.Timestamp:yyyy-MM-dd HH:mm:ss.fff}] [{level}] [{e.Context}] {e.Message}";
            if (e.StackTrace is not null)
                line += $"\n  {e.StackTrace.Replace("\n", "\n  ")}";
            return line + "\n";
        }
    }
}
