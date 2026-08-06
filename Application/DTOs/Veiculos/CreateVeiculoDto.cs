using System.ComponentModel.DataAnnotations;
using Domain.Enums;

namespace Application.DTOs.Veiculos {
    public record CreateVeiculoDto(
        [Required(ErrorMessage = "Marca é obrigatória.")]
        [MaxLength(50, ErrorMessage = "Marca deve ter no máximo 50 caracteres.")]
        string Marca,

        [Required(ErrorMessage = "Modelo é obrigatório.")]
        [MaxLength(50, ErrorMessage = "Modelo deve ter no máximo 50 caracteres.")]
        string Modelo,

        [Required(ErrorMessage = "Ano de fabricação é obrigatório.")]
        [Range(1900, 2100, ErrorMessage = "Ano de fabricação inválido.")]
        int AnoFabricacao,

        [Required(ErrorMessage = "Placa é obrigatória.")]
        [RegularExpression(@"^[A-Z]{3}\d[A-Z0-9]\d{2}$", ErrorMessage = "Placa deve seguir o padrão Mercosul (ABC1D23).")]
        string Placa,

        [Required(ErrorMessage = "Tipo de combustível é obrigatório.")]
        TipoCombustivel Combustivel,

        CategoriaCNH CategoriaMinimaCNH = CategoriaCNH.B,
        DateTime? VencimentoIPVA = null,
        DateTime? VencimentoLicenciamento = null,
        DateTime? VencimentoSeguro = null,
        int Quilometragem = 0
    );
}
