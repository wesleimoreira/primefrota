using System.ComponentModel.DataAnnotations;

namespace API.DTOs {
    public record FinalizarManutencaoDto(
        [Required(ErrorMessage = "Data de saída é obrigatória.")]
        DateTime DataSaida,

        [Required(ErrorMessage = "Custo final é obrigatório.")]
        [Range(0, double.MaxValue, ErrorMessage = "Custo final deve ser positivo.")]
        decimal CustoFinal
    );
}
