using System.ComponentModel.DataAnnotations;
using Domain.Enums;

namespace Application.DTOs.Abastecimentos {
    public record CreateAbastecimentoDto(
        [Required(ErrorMessage = "Veículo é obrigatório.")]
        Guid VeiculoId,

        [Required(ErrorMessage = "Motorista é obrigatório.")]
        Guid MotoristaId,

        [Required(ErrorMessage = "Data é obrigatória.")]
        DateTime Data,

        [Required(ErrorMessage = "Litros é obrigatório.")]
        [Range(0.1, double.MaxValue, ErrorMessage = "Litros deve ser maior que zero.")]
        decimal Litros,

        [Required(ErrorMessage = "Valor total é obrigatório.")]
        [Range(0.01, double.MaxValue, ErrorMessage = "Valor total deve ser maior que zero.")]
        decimal ValorTotal,

        [Required(ErrorMessage = "Quilometragem atual é obrigatória.")]
        [Range(0, int.MaxValue, ErrorMessage = "Quilometragem deve ser positiva.")]
        int QuilometragemAtual,

        [Required(ErrorMessage = "Tipo de combustível é obrigatório.")]
        TipoCombustivel TipoCombustivel
    );
}
