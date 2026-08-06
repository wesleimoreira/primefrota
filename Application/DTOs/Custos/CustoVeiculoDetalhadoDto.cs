namespace Application.DTOs.Custos {
    public record CustoItemDto(
        string Descricao,
        DateTime Data,
        decimal Valor,
        string Categoria
    );

    public record CustoVeiculoDetalhadoDto(
        Guid VeiculoId,
        string Placa,
        string Modelo,
        decimal TotalAbastecimentos,
        decimal TotalManutencoes,
        decimal TotalMultas,
        decimal CustoTotal,
        List<CustoItemDto> Detalhamento
    );
}
