namespace Web.Shared.Services.Logging {

    public interface IClientLogger {
        void LogInfo(string context, string message);
        void LogWarning(string context, string message);
        void LogError(string context, string message, Exception? ex = null);
        IReadOnlyList<ClientLogEntry> GetRecentLogs();
        string LogFilePath { get; }
    }
}
