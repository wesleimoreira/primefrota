namespace Application.DTOs.External {
    public record PrevisaoClimaDto(
        double Latitude,
        double Longitude,
        double TemperaturaAtual,
        double UmidadeRelativa,
        double VelocidadeVento,
        string Descricao,
        List<PrevisaoDiariaDto> ProximosDias);

    public record PrevisaoDiariaDto(
        DateTime Data,
        double TemperaturaMax,
        double TemperaturaMin,
        double PrecipitacaoMm,
        string Descricao);
}
