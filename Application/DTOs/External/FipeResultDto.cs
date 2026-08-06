namespace Application.DTOs.External {
    public record FipeMarcaDto(int Codigo, string Nome);
    public record FipeModeloDto(int Codigo, string Nome);
    public record FipeAnoDto(string Codigo, string Nome);
    public record FipeResultDto(
        string Valor,
        string Marca,
        string Modelo,
        int AnoModelo,
        string Combustivel,
        string CodigoFipe,
        string MesReferencia);
}
