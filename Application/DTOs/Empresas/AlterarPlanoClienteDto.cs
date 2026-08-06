using Domain.Enums;

namespace Application.DTOs.Empresas {
    public record AlterarPlanoClienteDto(
        TipoPlano Plano,
        int LimiteVeiculosExtra,
        int LimiteUsuariosExtra,
        int LimiteMotoristasExtra
    );
}
