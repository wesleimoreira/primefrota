using Domain.Enums;

namespace Application.DTOs.Admin {
    public record AlterarPlanoAdminDto(
        TipoPlano Plano,
        DateTime DataVencimento,
        decimal Valor,
        string Referencia
    );
}
