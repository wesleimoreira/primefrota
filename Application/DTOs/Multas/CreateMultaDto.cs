using System.ComponentModel.DataAnnotations;

namespace Application.DTOs.Multas {
    public record CreateMultaDto(
        [Required(ErrorMessage = "Veículo é obrigatório.")]
        Guid VeiculoId,

        [Required(ErrorMessage = "Motorista é obrigatório.")]
        Guid MotoristaId,

        [Required(ErrorMessage = "Data da ocorrência é obrigatória.")]
        DateTime DataOcorrencia,

        [Required(ErrorMessage = "Descrição é obrigatória.")]
        [MaxLength(500, ErrorMessage = "Descrição deve ter no máximo 500 caracteres.")]
        string Descricao,

        [Required(ErrorMessage = "Local é obrigatório.")]
        [MaxLength(200, ErrorMessage = "Local deve ter no máximo 200 caracteres.")]
        string Local,

        [Required(ErrorMessage = "Valor é obrigatório.")]
        [Range(0.01, double.MaxValue, ErrorMessage = "Valor deve ser maior que zero.")]
        decimal Valor,

        [Required(ErrorMessage = "Pontos é obrigatório.")]
        [Range(0, 100, ErrorMessage = "Pontos deve estar entre 0 e 100.")]
        int Pontos
    );
}
