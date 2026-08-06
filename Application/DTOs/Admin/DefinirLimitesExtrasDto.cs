namespace Application.DTOs.Admin {
    public record DefinirLimitesExtrasDto(
        int LimiteVeiculosExtra,
        int LimiteUsuariosExtra,
        int LimiteMotoristasExtra
    );
}
