namespace Application.DTOs.Custos {
    public record CustoHistoricoItemDto(
        int Ano,
        int Mes,
        decimal TotalAbastecimentos,
        decimal TotalManutencoes,
        decimal TotalMultas,
        decimal CustoTotal);

    public record CustoHistoricoDto(List<CustoHistoricoItemDto> Meses);
}
