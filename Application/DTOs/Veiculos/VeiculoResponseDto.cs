using Domain.Enums;

namespace Application.DTOs.Veiculos {
    public record VeiculoResponseDto(
        Guid Id,
        string Marca,
        string Modelo,
        int AnoFabricacao,
        int Quilometragem,
        string Placa,
        TipoCombustivel Combustivel,
        StatusVeiculo Status,
        CategoriaCNH CategoriaMinimaCNH,
        DateTime? VencimentoIPVA,
        DateTime? VencimentoLicenciamento,
        DateTime? VencimentoSeguro,
        bool DocumentacaoRegular,
        List<string> DocumentosProximosVencimento,
        DateTime CreatedAt,
        DateTime? UpdatedAt
    );
}
