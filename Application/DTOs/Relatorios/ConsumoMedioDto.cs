namespace Application.DTOs.Relatorios {
    public record ConsumoMedioDto(
        Guid VeiculoId,
        string Placa,
        string Modelo,
        int TotalKm,
        decimal TotalLitros,
        decimal ConsumoMedioKmL
    );
}
