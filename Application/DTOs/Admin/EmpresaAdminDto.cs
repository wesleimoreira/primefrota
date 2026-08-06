using Domain.Enums;

namespace Application.DTOs.Admin {
    public record EmpresaAdminDto(
        Guid Id,
        string Nome,
        string NomeFantasia,
        string CNPJ,
        string Email,
        string? Telefone,
        TipoPlano Plano,
        StatusEmpresa Status,
        DateTime DataVencimentoPlano,
        bool PlanoAtivo,
        int LimiteVeiculosEfetivo,
        int LimiteUsuariosEfetivo,
        int LimiteMotoristasEfetivo,
        int LimiteMotoristasExtra,
        int LimiteVeiculosExtra,
        int LimiteUsuariosExtra,
        int TotalVeiculos,
        int TotalUsuarios,
        int TotalMotoristas
    );
}
