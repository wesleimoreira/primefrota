namespace API.DTOs {
    public record AtualizarDocumentosDto(
        DateTime? VencimentoIPVA,
        DateTime? VencimentoLicenciamento,
        DateTime? VencimentoSeguro
    );
}
