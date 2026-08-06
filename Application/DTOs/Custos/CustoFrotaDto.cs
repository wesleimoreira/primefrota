namespace Application.DTOs.Custos {
    public record CustoFrotaDto(
        decimal TotalAbastecimentos,
        decimal TotalManutencoes,
        decimal TotalMultas,
        decimal CustoTotal,
        int TotalVeiculos,
        decimal CustoMedioPorVeiculo
    );
}
