using Application.DTOs.Admin;

namespace Application.Interfaces {
    public interface IPixService {
        PixResponseDto Gerar(decimal valor, string descricao);
    }
}
