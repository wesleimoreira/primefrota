namespace Application.DTOs.Custos {
    public record CustoComparativoItemDto(
        Guid VeiculoId,
        string Placa,
        string Modelo,
        decimal TotalAbastecimentos,
        decimal TotalManutencoes,
        decimal TotalMultas,
        decimal CustoTotal
    );

    public record CustoComparativoDto(
        DateTime DataInicio,
        DateTime DataFim,
        List<CustoComparativoItemDto> Veiculos
    );
}
