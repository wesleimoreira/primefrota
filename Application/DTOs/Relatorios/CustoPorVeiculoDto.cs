namespace Application.DTOs.Relatorios {
    public record CustoPorVeiculoDto(
        Guid VeiculoId,
        string Placa,
        string Modelo,
        decimal TotalAbastecimentos,
        decimal TotalManutencoes,
        decimal TotalMultas,
        decimal CustoTotal
    );
}
