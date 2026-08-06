namespace Application.DTOs.GPS {
    public record PontoGPSDto(
        double Latitude,
        double Longitude,
        double? Velocidade,
        double? Altitude,
        double? Precisao,
        DateTime Timestamp
    );

    public record RegistrarPontoGPSDto(
        double Latitude,
        double Longitude,
        double? Velocidade,
        double? Altitude,
        double? Precisao
    );

    public record PosicaoVeiculoDto(
        Guid VeiculoId,
        string Placa,
        string Modelo,
        double Latitude,
        double Longitude,
        double? Velocidade,
        DateTime UltimaAtualizacao
    );

    public record RotaViagemDto(
        Guid ViagemId,
        string Origem,
        string Destino,
        double? DistanciaGpsKm,
        List<PontoGPSDto> Pontos
    );
}
