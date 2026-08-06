using Domain.Enums;

namespace Application.DTOs.Pagamentos {
    public record PagamentoResponseDto(
        Guid Id,
        TipoPlano Plano,
        decimal Valor,
        string Referencia,
        DateTime DataVencimento,
        DateTime? DataPagamento,
        StatusPagamentoEmpresa Status
    );
}
