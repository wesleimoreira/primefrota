using System.ComponentModel.DataAnnotations;

namespace Application.DTOs.Viagens {
    public record CreateViagemDto(
        [Required(ErrorMessage = "Veículo é obrigatório.")]
        Guid VeiculoId,

        [Required(ErrorMessage = "Motorista é obrigatório.")]
        Guid MotoristaId,

        [Required(ErrorMessage = "Origem é obrigatória.")]
        [MaxLength(200, ErrorMessage = "Origem deve ter no máximo 200 caracteres.")]
        string Origem,

        [Required(ErrorMessage = "Destino é obrigatório.")]
        [MaxLength(200, ErrorMessage = "Destino deve ter no máximo 200 caracteres.")]
        string Destino,

        [Required(ErrorMessage = "Data de saída é obrigatória.")]
        DateTime DataSaida,

        [Required(ErrorMessage = "Km de saída é obrigatório.")]
        [Range(0, int.MaxValue, ErrorMessage = "Km de saída deve ser positivo.")]
        int KmSaida,

        [MaxLength(500, ErrorMessage = "Observações deve ter no máximo 500 caracteres.")]
        string? Observacoes = null
    );
}
