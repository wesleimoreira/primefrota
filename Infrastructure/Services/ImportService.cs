using System.Globalization;
using System.Text;
using System.Text.RegularExpressions;
using Application.DTOs.Import;
using Application.Interfaces;
using ClosedXML.Excel;
using Domain.Entities;
using Domain.Enums;
using Domain.Exceptions;
using Domain.Interfaces;
using Domain.ValueObjects;

namespace Infrastructure.Services {
    public partial class ImportService(
        IVeiculoRepository veiculoRepository,
        IMotoristaRepository motoristaRepository,
        IMultaRepository multaRepository,
        ITenantService tenantService) : IImportService {
        // ── Veículos ───────────────────────────────────────────

        public async Task<ImportResultDto> ValidarVeiculosAsync(Stream arquivo, string formato) => await ProcessarVeiculosAsync(arquivo, formato, salvar: false);

        public async Task<ImportResultDto> ImportarVeiculosAsync(Stream arquivo, string formato) => await ProcessarVeiculosAsync(arquivo, formato, salvar: true);

        private async Task<ImportResultDto> ProcessarVeiculosAsync(Stream arquivo, string formato, bool salvar) {
            Guid empresaId = tenantService.GetEmpresaId() ?? throw new DomainException("Empresa não identificada.");
            List<Dictionary<string, string>> linhas = LerLinhas(arquivo, formato, ["Marca", "Modelo", "AnoFabricacao", "Placa", "Combustivel", "CategoriaCNH"]);
            var erros = new List<ImportErroDto>();
            var veiculos = new List<Veiculo>();

            for (int i = 0; i < linhas.Count; i++) {
                Dictionary<string, string> row = linhas[i];
                int linha = i + 2; // +2: header + 0-index

                string marca = row.GetValueOrDefault("Marca")?.Trim() ?? "";
                string modelo = row.GetValueOrDefault("Modelo")?.Trim() ?? "";
                string anoStr = row.GetValueOrDefault("AnoFabricacao")?.Trim() ?? "";
                string placa = row.GetValueOrDefault("Placa")?.Trim().ToUpper() ?? "";
                string combustivelStr = row.GetValueOrDefault("Combustivel")?.Trim() ?? "";
                string categoriaStr = row.GetValueOrDefault("CategoriaCNH")?.Trim() ?? "";

                if (string.IsNullOrWhiteSpace(marca))
                    erros.Add(new ImportErroDto(linha, "Marca", "Marca é obrigatória"));
                if (string.IsNullOrWhiteSpace(modelo))
                    erros.Add(new ImportErroDto(linha, "Modelo", "Modelo é obrigatório"));

                if (!int.TryParse(anoStr, out var ano) || ano < 1950 || ano > DateTime.Now.Year + 1)
                    erros.Add(new ImportErroDto(linha, "AnoFabricacao", "Ano inválido (1950 a atual+1)"));

                if (!PlacaMercosulRegex().IsMatch(placa))
                    erros.Add(new ImportErroDto(linha, "Placa", "Placa deve estar no formato Mercosul (ABC1D23)"));

                if (!Enum.TryParse<TipoCombustivel>(combustivelStr, true, out var combustivel))
                    erros.Add(new ImportErroDto(linha, "Combustivel", "Combustível inválido (Gasolina, Alcool, Diesel, Flex, Eletrico)"));

                CategoriaCNH categoria = CategoriaCNH.B;
                if (!string.IsNullOrWhiteSpace(categoriaStr) && !Enum.TryParse(categoriaStr, true, out categoria))
                    erros.Add(new ImportErroDto(linha, "CategoriaCNH", "Categoria inválida (A, B, C, D, E)"));

                if (!erros.Any(e => e.Linha == linha))
                    veiculos.Add(new Veiculo(empresaId, marca, modelo, ano, placa, combustivel, categoria));
            }

            // Check duplicates within file
            var placasDuplicadas = veiculos.GroupBy(v => v.Placa).Where(g => g.Count() > 1).Select(g => g.Key).ToHashSet();
            foreach (Placa? placa in placasDuplicadas)
                erros.Add(new ImportErroDto(0, "Placa", $"Placa {placa} duplicada no arquivo"));

            int importadas = 0;
            if (salvar && erros.Count == 0) {
                foreach (Veiculo v in veiculos) {
                    await veiculoRepository.AddAsync(v);
                    importadas++;
                }
            }

            return new ImportResultDto(linhas.Count, veiculos.Count, importadas, erros);
        }

        // ── Motoristas ─────────────────────────────────────────

        public async Task<ImportResultDto> ValidarMotoristasAsync(Stream arquivo, string formato) => await ProcessarMotoristasAsync(arquivo, formato, salvar: false);

        public async Task<ImportResultDto> ImportarMotoristasAsync(Stream arquivo, string formato) => await ProcessarMotoristasAsync(arquivo, formato, salvar: true);

        private async Task<ImportResultDto> ProcessarMotoristasAsync(Stream arquivo, string formato, bool salvar) {
            Guid empresaId = tenantService.GetEmpresaId() ?? throw new DomainException("Empresa não identificada.");
            List<Dictionary<string, string>> linhas = LerLinhas(arquivo, formato, ["Nome", "CNH", "Telefone", "Email", "ValidadeCNH", "CategoriaCNH"]);
            var erros = new List<ImportErroDto>();
            var motoristas = new List<Motorista>();

            for (int i = 0; i < linhas.Count; i++) {
                Dictionary<string, string> row = linhas[i];
                int linha = i + 2;

                string nome = row.GetValueOrDefault("Nome")?.Trim() ?? "";
                string cnh = row.GetValueOrDefault("CNH")?.Trim() ?? "";
                string telefone = row.GetValueOrDefault("Telefone")?.Trim() ?? "";
                string email = row.GetValueOrDefault("Email")?.Trim() ?? "";
                string validadeStr = row.GetValueOrDefault("ValidadeCNH")?.Trim() ?? "";
                string categoriaStr = row.GetValueOrDefault("CategoriaCNH")?.Trim() ?? "";

                if (string.IsNullOrWhiteSpace(nome))
                    erros.Add(new ImportErroDto(linha, "Nome", "Nome é obrigatório"));

                if (!CnhRegex().IsMatch(cnh))
                    erros.Add(new ImportErroDto(linha, "CNH", "CNH deve ter 11 dígitos"));

                if (!TelefoneRegex().IsMatch(telefone))
                    erros.Add(new ImportErroDto(linha, "Telefone", "Telefone deve ter 10 ou 11 dígitos"));

                if (!EmailRegex().IsMatch(email))
                    erros.Add(new ImportErroDto(linha, "Email", "Email inválido"));

                if (!DateTime.TryParseExact(validadeStr, ["dd/MM/yyyy", "yyyy-MM-dd"], CultureInfo.InvariantCulture,
                        DateTimeStyles.None, out var validade))
                    erros.Add(new ImportErroDto(linha, "ValidadeCNH", "Data inválida (dd/MM/yyyy ou yyyy-MM-dd)"));

                CategoriaCNH categoria = CategoriaCNH.B;
                if (!string.IsNullOrWhiteSpace(categoriaStr) && !Enum.TryParse(categoriaStr, true, out categoria))
                    erros.Add(new ImportErroDto(linha, "CategoriaCNH", "Categoria inválida (A, B, C, D, E)"));

                if (!erros.Any(e => e.Linha == linha))
                    motoristas.Add(new Motorista(empresaId, nome, cnh, telefone, email, validade, categoria));
            }

            // Check duplicates within file
            var cnhsDuplicadas = motoristas.GroupBy(m => m.CNH).Where(g => g.Count() > 1).Select(g => g.Key).ToHashSet();
            foreach (string? c in cnhsDuplicadas)
                erros.Add(new ImportErroDto(0, "CNH", $"CNH {c} duplicada no arquivo"));

            int importadas = 0;
            if (salvar && erros.Count == 0) {
                foreach (Motorista m in motoristas) {
                    await motoristaRepository.AddAsync(m);
                    importadas++;
                }
            }

            return new ImportResultDto(linhas.Count, motoristas.Count, importadas, erros);
        }

        // ── Multas ─────────────────────────────────────────────

        public async Task<ImportResultDto> ValidarMultasAsync(Stream arquivo, string formato) => await ProcessarMultasAsync(arquivo, formato, salvar: false);

        public async Task<ImportResultDto> ImportarMultasAsync(Stream arquivo, string formato) => await ProcessarMultasAsync(arquivo, formato, salvar: true);

        private async Task<ImportResultDto> ProcessarMultasAsync(Stream arquivo, string formato, bool salvar) {
            Guid empresaId = tenantService.GetEmpresaId() ?? throw new DomainException("Empresa não identificada.");
            List<Dictionary<string, string>> linhas = LerLinhas(arquivo, formato, ["VeiculoId", "MotoristaId", "DataOcorrencia", "Descricao", "Local", "Valor", "Pontos"]);
            var erros = new List<ImportErroDto>();
            var multas = new List<Multa>();

            // Cache para evitar N+1 ao importar múltiplas multas do mesmo veículo/motorista
            var veiculoCache = new Dictionary<string, Guid?>(StringComparer.OrdinalIgnoreCase);
            var motoristaCache = new Dictionary<string, Guid?>(StringComparer.OrdinalIgnoreCase);

            for (int i = 0; i < linhas.Count; i++) {
                Dictionary<string, string> row = linhas[i];
                int linha = i + 2;

                string veiculoIdStr = row.GetValueOrDefault("VeiculoId")?.Trim() ?? "";
                string motoristaIdStr = row.GetValueOrDefault("MotoristaId")?.Trim() ?? "";
                string dataStr = row.GetValueOrDefault("DataOcorrencia")?.Trim() ?? "";
                string descricao = row.GetValueOrDefault("Descricao")?.Trim() ?? "";
                string local = row.GetValueOrDefault("Local")?.Trim() ?? "";
                string valorStr = row.GetValueOrDefault("Valor")?.Trim() ?? "";
                string pontosStr = row.GetValueOrDefault("Pontos")?.Trim() ?? "";

                // VeiculoId: aceita UUID ou Placa (ex: ABC1D23)
                Guid veiculoId = Guid.Empty;
                if (Guid.TryParse(veiculoIdStr, out Guid veiculoGuid)) {
                    veiculoId = veiculoGuid;
                }
                else {
                    string placaKey = veiculoIdStr.ToUpper();
                    if (!veiculoCache.TryGetValue(placaKey, out Guid? cachedId)) {
                        Veiculo? veiculo = await veiculoRepository.GetByPlacaAsync(placaKey);
                        cachedId = veiculo?.Id;
                        veiculoCache[placaKey] = cachedId;
                    }
                    if (cachedId.HasValue)
                        veiculoId = cachedId.Value;
                    else
                        erros.Add(new ImportErroDto(linha, "VeiculoId", $"Veículo não encontrado com placa '{veiculoIdStr}'"));
                }

                // MotoristaId: aceita UUID ou CNH (11 dígitos)
                Guid motoristaId = Guid.Empty;
                if (Guid.TryParse(motoristaIdStr, out Guid motoristaGuid)) {
                    motoristaId = motoristaGuid;
                }
                else {
                    if (!motoristaCache.TryGetValue(motoristaIdStr, out Guid? cachedMotoristaId)) {
                        Motorista? motorista = await motoristaRepository.GetByCNHAsync(motoristaIdStr);
                        cachedMotoristaId = motorista?.Id;
                        motoristaCache[motoristaIdStr] = cachedMotoristaId;
                    }
                    if (cachedMotoristaId.HasValue)
                        motoristaId = cachedMotoristaId.Value;
                    else
                        erros.Add(new ImportErroDto(linha, "MotoristaId", $"Motorista não encontrado com CNH '{motoristaIdStr}'"));
                }

                if (!DateTime.TryParseExact(dataStr, ["dd/MM/yyyy", "yyyy-MM-dd"], CultureInfo.InvariantCulture,
                        DateTimeStyles.None, out DateTime data) || data > DateTime.Now)
                    erros.Add(new ImportErroDto(linha, "DataOcorrencia", "Data inválida ou futura"));

                if (descricao.Length < 5)
                    erros.Add(new ImportErroDto(linha, "Descricao", "Descrição deve ter pelo menos 5 caracteres"));

                if (string.IsNullOrWhiteSpace(local))
                    erros.Add(new ImportErroDto(linha, "Local", "Local é obrigatório"));

                if (!decimal.TryParse(valorStr, NumberStyles.Any, CultureInfo.InvariantCulture, out decimal valor) || valor <= 0)
                    erros.Add(new ImportErroDto(linha, "Valor", "Valor deve ser maior que zero"));

                if (!int.TryParse(pontosStr, out int pontos) || pontos < 0 || pontos > 7)
                    erros.Add(new ImportErroDto(linha, "Pontos", "Pontos deve ser entre 0 e 7"));

                if (!erros.Any(e => e.Linha == linha))
                    multas.Add(new Multa(empresaId, veiculoId, motoristaId, data, descricao, local, valor, pontos));
            }

            int importadas = 0;
            if (salvar && erros.Count == 0) {
                foreach (Multa m in multas) {
                    await multaRepository.AddAsync(m);
                    importadas++;
                }
            }

            return new ImportResultDto(linhas.Count, multas.Count, importadas, erros);
        }

        // ── Leitura de arquivo ─────────────────────────────────

        private static List<Dictionary<string, string>> LerLinhas(Stream arquivo, string formato, string[] colunasEsperadas) {
            return formato.ToLower() switch {
                "xlsx" or "excel" => LerExcel(arquivo, colunasEsperadas),
                "csv" => LerCsv(arquivo, colunasEsperadas),
                _ => throw new ArgumentException($"Formato '{formato}' não suportado. Use 'xlsx' ou 'csv'.")
            };
        }

        private static List<Dictionary<string, string>> LerExcel(Stream arquivo, string[] colunasEsperadas) {
            using var workbook = new XLWorkbook(arquivo);
            IXLWorksheet ws = workbook.Worksheets.First();
            var result = new List<Dictionary<string, string>>();

            // Map header columns
            var headerMap = new Dictionary<int, string>();
            int lastCol = ws.LastColumnUsed()?.ColumnNumber() ?? 0;
            for (int col = 1; col <= lastCol; col++) {
                string header = ws.Cell(1, col).GetString().Trim();
                if (colunasEsperadas.Contains(header, StringComparer.OrdinalIgnoreCase))
                    headerMap[col] = colunasEsperadas.First(c => c.Equals(header, StringComparison.OrdinalIgnoreCase));
            }

            int lastRow = ws.LastRowUsed()?.RowNumber() ?? 0;
            for (int row = 2; row <= lastRow; row++) {
                var dict = new Dictionary<string, string>();
                foreach ((int col, string? name) in headerMap)
                    dict[name] = ws.Cell(row, col).GetString();
                if (dict.Values.Any(v => !string.IsNullOrWhiteSpace(v)))
                    result.Add(dict);
            }

            return result;
        }

        private static List<Dictionary<string, string>> LerCsv(Stream arquivo, string[] colunasEsperadas) {
            using var reader = new StreamReader(arquivo);
            var result = new List<Dictionary<string, string>>();

            string? headerLine = reader.ReadLine();
            if (string.IsNullOrWhiteSpace(headerLine)) return result;

            string[] headers = [.. headerLine.Split(';', ',').Select(h => h.Trim())];
            var headerMap = new Dictionary<int, string>();
            for (int i = 0; i < headers.Length; i++) {
                string? match = colunasEsperadas.FirstOrDefault(c => c.Equals(headers[i], StringComparison.OrdinalIgnoreCase));
                if (match != null) headerMap[i] = match;
            }

            while (reader.ReadLine() is { } line) {
                if (string.IsNullOrWhiteSpace(line)) continue;
                string[] values = line.Split(headerLine.Contains(';') ? ';' : ',');
                var dict = new Dictionary<string, string>();
                foreach ((int idx, string? name) in headerMap)
                    dict[name] = idx < values.Length ? values[idx].Trim() : "";
                result.Add(dict);
            }

            return result;
        }

        // ── Templates ─────────────────────────────────────────

        public Task<byte[]> GerarTemplateAsync(string entidade, string formato) {
            (string[]? headers, string[]? exemplo, Dictionary<string, string>? notas) = GetTemplateInfo(entidade);
            byte[] bytes = formato.ToLower() switch {
                "xlsx" => GerarTemplateXlsx(headers, exemplo, notas),
                "csv" => GerarTemplateCsv(headers, exemplo),
                _ => throw new ArgumentException($"Formato '{formato}' não suportado.")
            };
            return Task.FromResult(bytes);
        }

        private static (string[] Headers, string[] Exemplo, Dictionary<string, string> Notas) GetTemplateInfo(string entidade) {
            return entidade.ToLower() switch {
                "veiculos" => (
                    ["Marca", "Modelo", "AnoFabricacao", "Placa", "Combustivel", "CategoriaCNH"],
                    ["Toyota", "Corolla", DateTime.Now.Year.ToString(), "ABC1D23", "Flex", "B"],
                    new Dictionary<string, string> {
                        ["Combustivel"] = "Gasolina | Alcool | Diesel | Flex | Eletrico",
                        ["CategoriaCNH"] = "A | B | C | D | E",
                        ["AnoFabricacao"] = "Inteiro entre 1950 e ano atual+1",
                        ["Placa"] = "Formato Mercosul: ABC1D23"
                    }
                ),
                "motoristas" => (
                    ["Nome", "CNH", "Telefone", "Email", "ValidadeCNH", "CategoriaCNH"],
                    ["João Silva", "12345678901", "11987654321", "joao@email.com", "31/12/2026", "B"],
                    new Dictionary<string, string> {
                        ["CNH"] = "11 dígitos, somente números",
                        ["Telefone"] = "10 ou 11 dígitos, somente números",
                        ["ValidadeCNH"] = "dd/MM/yyyy ou yyyy-MM-dd",
                        ["CategoriaCNH"] = "A | B | C | D | E"
                    }
                ),
                "multas" => (
                    ["VeiculoId", "MotoristaId", "DataOcorrencia", "Descricao", "Local", "Valor", "Pontos"],
                    ["ABC1D23", "12345678901", "01/01/2025", "Excesso de velocidade", "Av. Paulista", "293.47", "5"],
                    new Dictionary<string, string> {
                        ["VeiculoId"] = "Placa do veículo (ex: ABC1D23) OU UUID do veículo",
                        ["MotoristaId"] = "CNH do motorista (11 dígitos) OU UUID do motorista",
                        ["DataOcorrencia"] = "dd/MM/yyyy ou yyyy-MM-dd — não pode ser futura",
                        ["Valor"] = "Decimal com ponto como separador (ex: 293.47)",
                        ["Pontos"] = "Inteiro de 0 a 7"
                    }
                ),
                _ => throw new ArgumentException($"Entidade '{entidade}' não suportada.")
            };
        }

        private static byte[] GerarTemplateXlsx(string[] headers, string[] exemplo, Dictionary<string, string> notas) {
            using var workbook = new XLWorkbook();
            IXLWorksheet ws = workbook.Worksheets.Add("Modelo");

            // Linha 1 — cabeçalhos
            for (int i = 0; i < headers.Length; i++) {
                IXLCell cell = ws.Cell(1, i + 1);
                cell.Value = headers[i];
                cell.Style.Font.Bold = true;
                cell.Style.Font.FontColor = XLColor.White;
                cell.Style.Fill.BackgroundColor = XLColor.FromHtml("#1565C0");
                cell.Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                cell.Style.Border.BottomBorder = XLBorderStyleValues.Thin;

                if (notas.TryGetValue(headers[i], out string? nota)) {
                    IXLComment comment = cell.GetComment();
                    comment.AddText(nota);
                    comment.Style.Size.Width = 220;
                    comment.Style.Size.Height = 60;
                }
            }

            // Linha 2 — exemplo
            for (int i = 0; i < exemplo.Length; i++) {
                IXLCell cell = ws.Cell(2, i + 1);
                cell.Value = exemplo[i];
                cell.Style.Fill.BackgroundColor = XLColor.FromHtml("#FFF9C4");
                cell.Style.Font.Italic = true;
            }
            ws.Cell(2, 1).GetComment().AddText("Linha de exemplo — substitua os valores ou remova esta linha antes de importar.");
            ws.SheetView.FreezeRows(1);
            ws.Columns().AdjustToContents(minWidth: 12, maxWidth: 50);

            using var ms = new MemoryStream();
            workbook.SaveAs(ms);
            return ms.ToArray();
        }

        private static byte[] GerarTemplateCsv(string[] headers, string[] exemplo) {
            var sb = new StringBuilder();
            sb.AppendLine(string.Join(";", headers));
            sb.AppendLine(string.Join(";", exemplo));
            return Encoding.UTF8.GetBytes(sb.ToString());
        }

        // ── Regex ──────────────────────────────────────────────

        [GeneratedRegex(@"^[A-Z]{3}\d[A-Z]\d{2}$")]
        private static partial Regex PlacaMercosulRegex();

        [GeneratedRegex(@"^\d{11}$")]
        private static partial Regex CnhRegex();

        [GeneratedRegex(@"^\d{10,11}$")]
        private static partial Regex TelefoneRegex();

        [GeneratedRegex(@"^[^@\s]+@[^@\s]+\.[^@\s]+$")]
        private static partial Regex EmailRegex();
    }
}
