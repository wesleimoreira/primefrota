using Domain.Enums;

namespace Application.DTOs.Integracoes {
    public record ConfiguracaoIntegracaoDto(
        Guid Id,
        TipoIntegracao Tipo,
        string Provedor,
        Dictionary<string, string> Configuracoes,
        bool Ativo);

    public record SalvarIntegracaoDto(
        TipoIntegracao Tipo,
        string Provedor,
        Dictionary<string, string> Configuracoes,
        bool Ativo);

    public record TesteIntegracaoResultDto(
        bool Sucesso,
        string Mensagem);
}
