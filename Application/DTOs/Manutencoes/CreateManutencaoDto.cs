using System.ComponentModel.DataAnnotations;
using Domain.Enums;

namespace Application.DTOs.Manutencoes {
    public record CreateManutencaoDto(
        [Required(ErrorMessage = "Veículo é obrigatório.")]
        Guid VeiculoId,

        [Required(ErrorMessage = "Descrição é obrigatória.")]
        [MaxLength(500, ErrorMessage = "Descrição deve ter no máximo 500 caracteres.")]
        string Descricao,

        [Required(ErrorMessage = "Data de entrada é obrigatória.")]
        DateTime DataEntrada,

        [Required(ErrorMessage = "Custo estimado é obrigatório.")]
        [Range(0, double.MaxValue, ErrorMessage = "Custo estimado deve ser positivo.")]
        decimal CustoEstimado,

        [Required(ErrorMessage = "Tipo de manutenção é obrigatório.")]
        TipoManutencao Tipo
    );
}
