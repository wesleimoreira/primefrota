using Domain.Enums;

namespace Application.DTOs.Empresas {
    public record EmpresaResponseDto(
        Guid Id,
        string Nome,
        string NomeFantasia,
        string CNPJ,
        string Email,
        string? Telefone,
        string? LogoUrl,
        string CorPrimaria,
        TipoPlano Plano,
        StatusEmpresa Status,
        DateTime DataVencimentoPlano,
        bool PlanoAtivo,
        int LimiteVeiculosExtra,
        int LimiteUsuariosExtra,
        int LimiteMotoristasExtra,
        int LimiteVeiculosEfetivo,
        int LimiteUsuariosEfetivo,
        int LimiteMotoristasEfetivo,
        int TotalVeiculos,
        int TotalUsuarios,
        int TotalMotoristas
    );
}
