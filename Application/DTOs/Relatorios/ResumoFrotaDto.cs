namespace Application.DTOs.Relatorios {
    public record ResumoFrotaDto(
        int TotalVeiculos,
        int VeiculosAtivos,
        int VeiculosEmManutencao,
        int VeiculosDesativados,
        int TotalMotoristas,
        int MotoristasAtivos,
        int MotoristasInativos,
        int ViagensAtivas,
        int ManutencoesAtivas
    );
}
