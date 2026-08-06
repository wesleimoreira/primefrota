using System.Collections.Concurrent;
using Web.Shared.Services.Logging;

namespace Web.Services.Logging {

    public sealed class ClientLogger : IClientLogger {
        private const int MaxMemoryEntries = 300;

        private readonly ConcurrentQueue<ClientLogEntry> _buffer = new();
        private readonly string _logFilePath;
        private readonly SemaphoreSlim _fileLock = new(1, 1);

        public string LogFilePath => _logFilePath;

        public ClientLogger() {
            string? logsDir = Path.Combine(FileSystem.AppDataDirectory, "logs");
            Directory.CreateDirectory(logsDir);
            // Arquivo rotacionado por dia: frota-web-20260225.log
            _logFilePath = Path.Combine(logsDir, $"frota-web-{DateTime.Today:yyyyMMdd}.log");
        }

        public void LogInfo(string context, string message) => Write(ClientLogLevel.Info, context, message, null);

        public void LogWarning(string context, string message) => Write(ClientLogLevel.Warning, context, message, null);

        public void LogError(string context, string message, Exception? ex = null) => Write(ClientLogLevel.Error, context, message, ex);

        public IReadOnlyList<ClientLogEntry> GetRecentLogs() => [.. _buffer];

        private void Write(ClientLogLevel level, string context, string message, Exception? ex) {
            var entry = new ClientLogEntry(DateTime.Now, level, context, message, ex is null ? null : $"{ex.GetType().Name}: {ex.Message}\n{ex.StackTrace}");

            _buffer.Enqueue(entry);

            // Mantém apenas os últimos MaxMemoryEntries
            while (_buffer.Count > MaxMemoryEntries) _buffer.TryDequeue(out _);

            // Escrita no arquivo em background (não bloqueia a UI)
            _ = WriteToFileAsync(entry);
        }

        private async Task WriteToFileAsync(ClientLogEntry entry) {
            string line = FormatLine(entry);
            await _fileLock.WaitAsync();
            try {
                await File.AppendAllTextAsync(_logFilePath, line);
            }
            catch {
                // Falha silenciosa: não podemos logar uma falha de log
            }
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
