namespace Application.DTOs.Relatorios {
    public record DocumentoVencendoDto(
        Guid VeiculoId,
        string Placa,
        string Modelo,
        List<string> DocumentosProximosVencimento
    );
}
