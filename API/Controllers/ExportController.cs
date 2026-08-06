using API.Authorization;
using Application.DTOs.Custos;
using Application.DTOs.Relatorios;
using Application.Interfaces;
using Domain.Enums;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace API.Controllers {
    [ApiController]
    [Route("api/[controller]")]
    [Authorize(Roles = "Admin,Administrativo")]
    [RequirePlan(TipoPlano.Essencial)]
    public class ExportController(
        [FromKeyedServices("excel")] IExportService excelService,
        [FromKeyedServices("pdf")] IExportService pdfService,
        IRelatorioService relatorioService,
        ICustoService custoService) : ControllerBase {
        // ── Excel ──────────────────────────────────────────────

        [HttpGet("custos-por-veiculo/excel")]
        public async Task<IActionResult> CustosPorVeiculoExcel(
            [FromQuery] DateTime dataInicio, [FromQuery] DateTime dataFim) {
            IEnumerable<CustoPorVeiculoDto> dados = await relatorioService.GetCustosPorVeiculoAsync(dataInicio, dataFim);
            byte[] bytes = excelService.ExportarParaExcel(dados, "Custos por Veículo");
            return File(bytes, ContentTypes.Excel, $"custos-veiculo-{dataFim:yyyy-MM-dd}.xlsx");
        }

        [HttpGet("consumo-medio/excel")]
        public async Task<IActionResult> ConsumoMedioExcel() {
            IEnumerable<ConsumoMedioDto> dados = await relatorioService.GetConsumoMedioAsync();
            byte[] bytes = excelService.ExportarParaExcel(dados, "Consumo Médio");
            return File(bytes, ContentTypes.Excel, "consumo-medio.xlsx");
        }

        [HttpGet("multas-por-periodo/excel")]
        public async Task<IActionResult> MultasPorPeriodoExcel(
            [FromQuery] DateTime dataInicio, [FromQuery] DateTime dataFim) {
            IEnumerable<MultasPorMotoristaDto> dados = await relatorioService.GetMultasPorPeriodoAsync(dataInicio, dataFim);
            byte[] bytes = excelService.ExportarParaExcel(dados, "Multas por Período");
            return File(bytes, ContentTypes.Excel, $"multas-{dataFim:yyyy-MM-dd}.xlsx");
        }

        [HttpGet("documentos-vencendo/excel")]
        public async Task<IActionResult> DocumentosVencendoExcel() {
            IEnumerable<DocumentoVencendoDto> dados = await relatorioService.GetDocumentosVencendoAsync();
            byte[] bytes = excelService.ExportarParaExcel(dados, "Documentos Vencendo");
            return File(bytes, ContentTypes.Excel, "documentos-vencendo.xlsx");
        }

        [HttpGet("resumo-frota/excel")]
        public async Task<IActionResult> ResumoFrotaExcel() {
            ResumoFrotaDto dados = await relatorioService.GetResumoFrotaAsync();
            byte[] bytes = excelService.ExportarResumoFrotaExcel(dados);
            return File(bytes, ContentTypes.Excel, "resumo-frota.xlsx");
        }

        [HttpGet("custo-veiculo/{veiculoId:guid}/excel")]
        public async Task<IActionResult> CustoVeiculoExcel(
            Guid veiculoId, [FromQuery] DateTime dataInicio, [FromQuery] DateTime dataFim) {
            CustoVeiculoDetalhadoDto dados = await custoService.GetCustoVeiculoAsync(veiculoId, dataInicio, dataFim);
            byte[] bytes = excelService.ExportarCustoVeiculoExcel(dados);
            return File(bytes, ContentTypes.Excel, $"custo-{dados.Placa}-{dataFim:yyyy-MM-dd}.xlsx");
        }

        [HttpGet("comparativo/excel")]
        public async Task<IActionResult> ComparativoExcel(
            [FromQuery] DateTime dataInicio, [FromQuery] DateTime dataFim) {
            CustoComparativoDto dados = await custoService.GetComparativoAsync(dataInicio, dataFim);
            byte[] bytes = excelService.ExportarParaExcel(dados.Veiculos, "Comparativo de Custos");
            return File(bytes, ContentTypes.Excel, $"comparativo-{dataFim:yyyy-MM-dd}.xlsx");
        }

        // ── PDF ────────────────────────────────────────────────

        [HttpGet("resumo-frota/pdf")]
        public async Task<IActionResult> ResumoFrotaPdf() {
            ResumoFrotaDto dados = await relatorioService.GetResumoFrotaAsync();
            byte[] bytes = pdfService.ExportarResumoFrotaPdf(dados);
            return File(bytes, ContentTypes.Pdf, "resumo-frota.pdf");
        }

        [HttpGet("custo-veiculo/{veiculoId:guid}/pdf")]
        public async Task<IActionResult> CustoVeiculoPdf(
            Guid veiculoId, [FromQuery] DateTime dataInicio, [FromQuery] DateTime dataFim) {
            CustoVeiculoDetalhadoDto dados = await custoService.GetCustoVeiculoAsync(veiculoId, dataInicio, dataFim);
            byte[] bytes = pdfService.ExportarCustoVeiculoPdf(dados);
            return File(bytes, ContentTypes.Pdf, $"custo-{dados.Placa}-{dataFim:yyyy-MM-dd}.pdf");
        }

        [HttpGet("consumo-medio/pdf")]
        public async Task<IActionResult> ConsumoMedioPdf() {
            IEnumerable<ConsumoMedioDto> dados = await relatorioService.GetConsumoMedioAsync();
            byte[] bytes = pdfService.ExportarParaPdf(dados, "Consumo Médio");
            return File(bytes, ContentTypes.Pdf, "consumo-medio.pdf");
        }

        [HttpGet("multas-por-periodo/pdf")]
        public async Task<IActionResult> MultasPorPeriodoPdf(
            [FromQuery] DateTime dataInicio, [FromQuery] DateTime dataFim) {
            IEnumerable<MultasPorMotoristaDto> dados = await relatorioService.GetMultasPorPeriodoAsync(dataInicio, dataFim);
            byte[] bytes = pdfService.ExportarParaPdf(dados, "Multas por Período");
            return File(bytes, ContentTypes.Pdf, $"multas-{dataFim:yyyy-MM-dd}.pdf");
        }

        private static class ContentTypes {
            public const string Excel = "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet";
            public const string Pdf = "application/pdf";
        }
    }
}
