namespace API.DTOs {
    public record ClientLogBatchDto(
        string? Platform,
        List<ClientLogEntryDto> Entries
    );

    public record ClientLogEntryDto(
        DateTime Timestamp,
        string Level,
        string Context,
        string Message,
        string? StackTrace
    );
}
