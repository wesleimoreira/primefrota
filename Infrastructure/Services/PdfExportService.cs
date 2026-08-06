using System.Reflection;
using Application.DTOs.Custos;
using Application.DTOs.Relatorios;
using Application.Interfaces;
using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;

namespace Infrastructure.Services {
    public class PdfExportService : IExportService {
        public PdfExportService() {
            QuestPDF.Settings.License = LicenseType.Community;
        }

        public byte[] ExportarParaPdf<T>(IEnumerable<T> dados, string titulo) {
            PropertyInfo[] properties = typeof(T).GetProperties(BindingFlags.Public | BindingFlags.Instance);
            var items = dados.ToList();

            return Document.Create(container => {
                container.Page(page => {
                    page.Size(PageSizes.A4.Landscape());
                    page.Margin(30);
                    page.DefaultTextStyle(x => x.FontSize(9));

                    page.Header().Text(titulo).Bold().FontSize(16).FontColor(Colors.Blue.Darken2);

                    page.Content().PaddingVertical(10).Table(table => {
                        table.ColumnsDefinition(columns => {
                            foreach (var _ in properties)
                                columns.RelativeColumn();
                        });

                        // Header
                        foreach (PropertyInfo prop in properties) {
                            table.Cell().Background(Colors.Blue.Lighten3).Padding(5)
                                .Text(prop.Name).Bold().FontSize(8);
                        }

                        // Data
                        foreach (T? item in items) {
                            foreach (PropertyInfo prop in properties) {
                                object? value = prop.GetValue(item);
                                string text = FormatValue(value);
                                table.Cell().BorderBottom(1).BorderColor(Colors.Grey.Lighten2).Padding(4).Text(text).FontSize(8);
                            }
                        }
                    });

                    page.Footer().AlignCenter().Text(x => {
                        x.Span("Página ");
                        x.CurrentPageNumber();
                        x.Span(" de ");
                        x.TotalPages();
                    });
                });
            }).GeneratePdf();
        }

        public byte[] ExportarResumoFrotaPdf(ResumoFrotaDto dados) {
            return Document.Create(container => {
                container.Page(page => {
                    page.Size(PageSizes.A4);
                    page.Margin(30);
                    page.DefaultTextStyle(x => x.FontSize(10));

                    page.Header().Text("Resumo da Frota").Bold().FontSize(18).FontColor(Colors.Blue.Darken2);

                    page.Content().PaddingVertical(15).Column(col => {
                        col.Spacing(10);

                        // Veículos
                        col.Item().Text("Veículos").Bold().FontSize(14);
                        col.Item().Table(table => {
                            table.ColumnsDefinition(c => {
                                c.RelativeColumn(2);
                                c.RelativeColumn(1);
                            });
                            AddSummaryRow(table, "Total", dados.TotalVeiculos.ToString());
                            AddSummaryRow(table, "Ativos", dados.VeiculosAtivos.ToString());
                            AddSummaryRow(table, "Em Manutenção", dados.VeiculosEmManutencao.ToString());
                            AddSummaryRow(table, "Desativados", dados.VeiculosDesativados.ToString());
                        });

                        col.Item().PaddingTop(5);

                        // Motoristas
                        col.Item().Text("Motoristas").Bold().FontSize(14);
                        col.Item().Table(table => {
                            table.ColumnsDefinition(c => {
                                c.RelativeColumn(2);
                                c.RelativeColumn(1);
                            });
                            AddSummaryRow(table, "Total", dados.TotalMotoristas.ToString());
                            AddSummaryRow(table, "Ativos", dados.MotoristasAtivos.ToString());
                            AddSummaryRow(table, "Inativos", dados.MotoristasInativos.ToString());
                        });

                        col.Item().PaddingTop(5);

                        // Operação
                        col.Item().Text("Operação").Bold().FontSize(14);
                        col.Item().Table(table => {
                            table.ColumnsDefinition(c => {
                                c.RelativeColumn(2);
                                c.RelativeColumn(1);
                            });
                            AddSummaryRow(table, "Viagens Ativas", dados.ViagensAtivas.ToString());
                            AddSummaryRow(table, "Manutenções Ativas", dados.ManutencoesAtivas.ToString());
                        });
                    });

                    page.Footer().AlignCenter().Text(x => {
                        x.Span("Gerado em ");
                        x.Span(DateTime.Now.ToString("dd/MM/yyyy HH:mm"));
                    });
                });
            }).GeneratePdf();
        }

        public byte[] ExportarCustoVeiculoPdf(CustoVeiculoDetalhadoDto dados) {
            return Document.Create(container => {
                container.Page(page => {
                    page.Size(PageSizes.A4);
                    page.Margin(30);
                    page.DefaultTextStyle(x => x.FontSize(10));

                    page.Header().Column(col => {
                        col.Item().Text($"Custo do Veículo: {dados.Placa} - {dados.Modelo}")
                            .Bold().FontSize(16).FontColor(Colors.Blue.Darken2);
                    });

                    page.Content().PaddingVertical(15).Column(col => {
                        col.Spacing(8);

                        // Summary
                        col.Item().Table(table => {
                            table.ColumnsDefinition(c => {
                                c.RelativeColumn(2);
                                c.RelativeColumn(1);
                            });
                            AddSummaryRow(table, "Total Abastecimentos", dados.TotalAbastecimentos.ToString("R$ #,##0.00"));
                            AddSummaryRow(table, "Total Manutenções", dados.TotalManutencoes.ToString("R$ #,##0.00"));
                            AddSummaryRow(table, "Total Multas", dados.TotalMultas.ToString("R$ #,##0.00"));
                            AddSummaryRowBold(table, "Custo Total", dados.CustoTotal.ToString("R$ #,##0.00"));
                        });

                        col.Item().PaddingTop(10);
                        col.Item().Text("Detalhamento").Bold().FontSize(14);

                        // Detail table
                        col.Item().Table(table => {
                            table.ColumnsDefinition(c => {
                                c.RelativeColumn(3);
                                c.RelativeColumn(1);
                                c.RelativeColumn(1);
                                c.RelativeColumn(1);
                            });

                            // Header
                            table.Cell().Background(Colors.Blue.Lighten3).Padding(5).Text("Descrição").Bold();
                            table.Cell().Background(Colors.Blue.Lighten3).Padding(5).Text("Data").Bold();
                            table.Cell().Background(Colors.Blue.Lighten3).Padding(5).Text("Valor").Bold();
                            table.Cell().Background(Colors.Blue.Lighten3).Padding(5).Text("Categoria").Bold();

                            foreach (CustoItemDto item in dados.Detalhamento) {
                                table.Cell().BorderBottom(1).BorderColor(Colors.Grey.Lighten2).Padding(4).Text(item.Descricao);
                                table.Cell().BorderBottom(1).BorderColor(Colors.Grey.Lighten2).Padding(4).Text(item.Data.ToString("dd/MM/yyyy"));
                                table.Cell().BorderBottom(1).BorderColor(Colors.Grey.Lighten2).Padding(4).Text(item.Valor.ToString("R$ #,##0.00"));
                                table.Cell().BorderBottom(1).BorderColor(Colors.Grey.Lighten2).Padding(4).Text(item.Categoria);
                            }
                        });
                    });

                    page.Footer().AlignCenter().Text(x => {
                        x.Span("Página ");
                        x.CurrentPageNumber();
                        x.Span(" de ");
                        x.TotalPages();
                    });
                });
            }).GeneratePdf();
        }

        // Excel methods delegated to ExcelExportService - these are no-ops here
        byte[] IExportService.ExportarParaExcel<T>(IEnumerable<T> dados, string nomePlanilha) => [];
        byte[] IExportService.ExportarCustoVeiculoExcel(CustoVeiculoDetalhadoDto dados) => [];
        byte[] IExportService.ExportarResumoFrotaExcel(ResumoFrotaDto dados) => [];

        private static void AddSummaryRow(TableDescriptor table, string label, string value) {
            table.Cell().Padding(4).Text(label);
            table.Cell().Padding(4).Text(value);
        }

        private static void AddSummaryRowBold(TableDescriptor table, string label, string value) {
            table.Cell().Padding(4).Text(label).Bold();
            table.Cell().Padding(4).Text(value).Bold();
        }

        private static string FormatValue(object? value) => value switch {
            null => "",
            DateTime dt => dt.ToString("dd/MM/yyyy"),
            decimal d => d.ToString("#,##0.00"),
            double dbl => dbl.ToString("#,##0.00"),
            bool b => b ? "Sim" : "Não",
            IEnumerable<string> list => string.Join(", ", list),
            _ => value.ToString() ?? ""
        };
    }
}
