namespace Application.DTOs.Empresas {
    public record AtualizarPerfilEmpresaDto(
        string Nome,
        string NomeFantasia,
        string? Telefone,
        string CorPrimaria
    );
}
