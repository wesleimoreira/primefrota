namespace Application.DTOs.Import {
    public record ImportResultDto(
        int TotalLinhas,
        int Validas,
        int Importadas,
        List<ImportErroDto> Erros
    );

    public record ImportErroDto(int Linha, string Campo, string Erro);
}
