namespace Web.Shared.Services.Logging {

    public enum ClientLogLevel { Info, Warning, Error }

    public sealed record ClientLogEntry(
        DateTime Timestamp,
        ClientLogLevel Level,
        string Context,
        string Message,
        string? StackTrace = null
    );
}
