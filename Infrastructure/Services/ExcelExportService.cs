using System.Reflection;
using Application.DTOs.Custos;
using Application.DTOs.Relatorios;
using Application.Interfaces;
using ClosedXML.Excel;

namespace Infrastructure.Services {
    public class ExcelExportService : IExportService {
        public byte[] ExportarParaExcel<T>(IEnumerable<T> dados, string nomePlanilha) {
            using var workbook = new XLWorkbook();
            IXLWorksheet worksheet = workbook.Worksheets.Add(nomePlanilha);

            PropertyInfo[] properties = typeof(T).GetProperties(BindingFlags.Public | BindingFlags.Instance);

            // Header
            for (int i = 0; i < properties.Length; i++) {
                IXLCell cell = worksheet.Cell(1, i + 1);
                cell.Value = properties[i].Name;
                cell.Style.Font.Bold = true;
                cell.Style.Fill.BackgroundColor = XLColor.LightSteelBlue;
            }

            // Data
            int row = 2;
            foreach (T? item in dados) {
                for (int col = 0; col < properties.Length; col++) {
                    object? value = properties[col].GetValue(item);
                    IXLCell cell = worksheet.Cell(row, col + 1);
                    SetCellValue(cell, value);
                }
                row++;
            }

            worksheet.Columns().AdjustToContents();
            return WorkbookToBytes(workbook);
        }

        public byte[] ExportarCustoVeiculoExcel(CustoVeiculoDetalhadoDto dados) {
            using var workbook = new XLWorkbook();
            IXLWorksheet ws = workbook.Worksheets.Add("Custo Veículo");

            // Header info
            ws.Cell(1, 1).Value = "Veículo";
            ws.Cell(1, 2).Value = $"{dados.Placa} - {dados.Modelo}";
            ws.Cell(2, 1).Value = "Total Abastecimentos";
            ws.Cell(2, 2).Value = dados.TotalAbastecimentos;
            ws.Cell(2, 2).Style.NumberFormat.Format = "R$ #,##0.00";
            ws.Cell(3, 1).Value = "Total Manutenções";
            ws.Cell(3, 2).Value = dados.TotalManutencoes;
            ws.Cell(3, 2).Style.NumberFormat.Format = "R$ #,##0.00";
            ws.Cell(4, 1).Value = "Total Multas";
            ws.Cell(4, 2).Value = dados.TotalMultas;
            ws.Cell(4, 2).Style.NumberFormat.Format = "R$ #,##0.00";
            ws.Cell(5, 1).Value = "Custo Total";
            ws.Cell(5, 2).Value = dados.CustoTotal;
            ws.Cell(5, 2).Style.NumberFormat.Format = "R$ #,##0.00";
            ws.Cell(5, 1).Style.Font.Bold = true;
            ws.Cell(5, 2).Style.Font.Bold = true;

            // Detail table
            ws.Cell(7, 1).Value = "Descrição";
            ws.Cell(7, 2).Value = "Data";
            ws.Cell(7, 3).Value = "Valor";
            ws.Cell(7, 4).Value = "Categoria";
            ws.Range(7, 1, 7, 4).Style.Font.Bold = true;
            ws.Range(7, 1, 7, 4).Style.Fill.BackgroundColor = XLColor.LightSteelBlue;

            int row = 8;
            foreach (CustoItemDto item in dados.Detalhamento) {
                ws.Cell(row, 1).Value = item.Descricao;
                ws.Cell(row, 2).Value = item.Data;
                ws.Cell(row, 2).Style.NumberFormat.Format = "dd/MM/yyyy";
                ws.Cell(row, 3).Value = item.Valor;
                ws.Cell(row, 3).Style.NumberFormat.Format = "R$ #,##0.00";
                ws.Cell(row, 4).Value = item.Categoria;
                row++;
            }

            ws.Columns().AdjustToContents();
            return WorkbookToBytes(workbook);
        }

        public byte[] ExportarResumoFrotaExcel(ResumoFrotaDto dados) {
            using var workbook = new XLWorkbook();
            IXLWorksheet ws = workbook.Worksheets.Add("Resumo Frota");

            ws.Cell(1, 1).Value = "Resumo da Frota";
            ws.Cell(1, 1).Style.Font.Bold = true;
            ws.Cell(1, 1).Style.Font.FontSize = 14;

            ws.Cell(3, 1).Value = "Veículos";
            ws.Cell(3, 1).Style.Font.Bold = true;
            ws.Cell(4, 1).Value = "Total";
            ws.Cell(4, 2).Value = dados.TotalVeiculos;
            ws.Cell(5, 1).Value = "Ativos";
            ws.Cell(5, 2).Value = dados.VeiculosAtivos;
            ws.Cell(6, 1).Value = "Em Manutenção";
            ws.Cell(6, 2).Value = dados.VeiculosEmManutencao;
            ws.Cell(7, 1).Value = "Desativados";
            ws.Cell(7, 2).Value = dados.VeiculosDesativados;

            ws.Cell(9, 1).Value = "Motoristas";
            ws.Cell(9, 1).Style.Font.Bold = true;
            ws.Cell(10, 1).Value = "Total";
            ws.Cell(10, 2).Value = dados.TotalMotoristas;
            ws.Cell(11, 1).Value = "Ativos";
            ws.Cell(11, 2).Value = dados.MotoristasAtivos;
            ws.Cell(12, 1).Value = "Inativos";
            ws.Cell(12, 2).Value = dados.MotoristasInativos;

            ws.Cell(14, 1).Value = "Operação";
            ws.Cell(14, 1).Style.Font.Bold = true;
            ws.Cell(15, 1).Value = "Viagens Ativas";
            ws.Cell(15, 2).Value = dados.ViagensAtivas;
            ws.Cell(16, 1).Value = "Manutenções Ativas";
            ws.Cell(16, 2).Value = dados.ManutencoesAtivas;

            ws.Columns().AdjustToContents();
            return WorkbookToBytes(workbook);
        }

        // PDF methods delegated to PdfExportService - these are no-ops here
        public byte[] ExportarParaPdf<T>(IEnumerable<T> dados, string titulo) => [];
        public byte[] ExportarResumoFrotaPdf(ResumoFrotaDto dados) => [];
        public byte[] ExportarCustoVeiculoPdf(CustoVeiculoDetalhadoDto dados) => [];

        private static void SetCellValue(IXLCell cell, object? value) {
            switch (value) {
                case null:
                    cell.Value = "";
                    break;
                case DateTime dt:
                    cell.Value = dt;
                    cell.Style.NumberFormat.Format = "dd/MM/yyyy";
                    break;
                case decimal d:
                    cell.Value = d;
                    cell.Style.NumberFormat.Format = "#,##0.00";
                    break;
                case double dbl:
                    cell.Value = dbl;
                    cell.Style.NumberFormat.Format = "#,##0.00";
                    break;
                case int i:
                    cell.Value = i;
                    break;
                case bool b:
                    cell.Value = b ? "Sim" : "Não";
                    break;
                case IEnumerable<string> list:
                    cell.Value = string.Join(", ", list);
                    break;
                default:
                    cell.Value = value.ToString();
                    break;
            }
        }

        private static byte[] WorkbookToBytes(XLWorkbook workbook) {
            using var stream = new MemoryStream();
            workbook.SaveAs(stream);
            return stream.ToArray();
        }
    }
}
