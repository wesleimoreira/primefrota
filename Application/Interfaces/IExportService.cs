using Application.DTOs.Custos;
using Application.DTOs.Relatorios;

namespace Application.Interfaces {
    public interface IExportService {
        byte[] ExportarParaExcel<T>(IEnumerable<T> dados, string nomePlanilha);
        byte[] ExportarCustoVeiculoExcel(CustoVeiculoDetalhadoDto dados);
        byte[] ExportarResumoFrotaExcel(ResumoFrotaDto dados);
        byte[] ExportarParaPdf<T>(IEnumerable<T> dados, string titulo);
        byte[] ExportarResumoFrotaPdf(ResumoFrotaDto dados);
        byte[] ExportarCustoVeiculoPdf(CustoVeiculoDetalhadoDto dados);
    }
}
