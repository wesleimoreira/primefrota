namespace Application.DTOs.Empresas {
    public record CadastrarEmpresaDto(
        string Nome,
        string NomeFantasia,
        string CNPJ,
        string Email,
        string AdminNome,
        string AdminSenha
    );
}
