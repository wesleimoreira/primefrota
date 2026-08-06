namespace Application.DTOs.Admin {
    public record PixResponseDto(
        string Payload,
        string QrCodeBase64
    );
}
