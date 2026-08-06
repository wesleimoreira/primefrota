namespace Application.DTOs.Alertas {
    public record AlertaResponseDto(
        Guid Id,
        Guid? VeiculoId,
        Guid? MotoristaId,
        string Tipo,
        string Gravidade,
        string Mensagem,
        bool Lido,
        DateTime? NotificadoEm,
        DateTime CreatedAt,
        DateTime? UpdatedAt
    );
}
