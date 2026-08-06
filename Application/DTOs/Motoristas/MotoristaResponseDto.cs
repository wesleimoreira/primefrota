using Domain.Enums;

namespace Application.DTOs.Motoristas {
    public record MotoristaResponseDto(
        Guid Id,
        string Nome,
        string CNH,
        string Telefone,
        string Email,
        StatusMotorista Status,
        DateTime ValidadeCNH,
        bool CNHValida,
        CategoriaCNH CategoriaCNH,
        int PontosAcumulados,
        DateTime CreatedAt,
        DateTime? UpdatedAt
    );
}
