namespace Application.DTOs.External {
    public record GeocodingResultDto(
        string DisplayName,
        double Latitude,
        double Longitude);

    public record ReverseGeocodingResultDto(
        string DisplayName,
        string? Road,
        string? City,
        string? State,
        string? Country);
}
