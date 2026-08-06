using API.Authorization;
using Application.DTOs.Import;
using Application.Interfaces;
using Domain.Enums;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace API.Controllers {
    [ApiController]
    [Route("api/[controller]")]
    [Authorize(Roles = "Admin,Administrativo")]
    [RequirePlan(TipoPlano.Essencial)]
    public class ImportController(IImportService importService) : ControllerBase {
        [HttpPost("veiculos/validar")]
        public async Task<IActionResult> ValidarVeiculos(IFormFile arquivo) {
            (Stream? stream, string? formato) = await ValidarArquivo(arquivo);
            ImportResultDto result = await importService.ValidarVeiculosAsync(stream, formato);
            return Ok(result);
        }

        [HttpPost("veiculos")]
        public async Task<IActionResult> ImportarVeiculos(IFormFile arquivo) {
            (Stream? stream, string? formato) = await ValidarArquivo(arquivo);
            ImportResultDto result = await importService.ImportarVeiculosAsync(stream, formato);
            return Ok(result);
        }

        [HttpPost("motoristas/validar")]
        public async Task<IActionResult> ValidarMotoristas(IFormFile arquivo) {
            (Stream? stream, string? formato) = await ValidarArquivo(arquivo);
            ImportResultDto result = await importService.ValidarMotoristasAsync(stream, formato);
            return Ok(result);
        }

        [HttpPost("motoristas")]
        public async Task<IActionResult> ImportarMotoristas(IFormFile arquivo) {
            (Stream? stream, string? formato) = await ValidarArquivo(arquivo);
            ImportResultDto result = await importService.ImportarMotoristasAsync(stream, formato);
            return Ok(result);
        }

        [HttpPost("multas/validar")]
        public async Task<IActionResult> ValidarMultas(IFormFile arquivo) {
            (Stream? stream, string? formato) = await ValidarArquivo(arquivo);
            ImportResultDto result = await importService.ValidarMultasAsync(stream, formato);
            return Ok(result);
        }

        [HttpPost("multas")]
        public async Task<IActionResult> ImportarMultas(IFormFile arquivo) {
            (Stream? stream, string? formato) = await ValidarArquivo(arquivo);
            ImportResultDto result = await importService.ImportarMultasAsync(stream, formato);
            return Ok(result);
        }

        [HttpGet("template/{entidade}")]
        public async Task<IActionResult> GetTemplate(string entidade, [FromQuery] string formato = "xlsx") {
            byte[] bytes = await importService.GerarTemplateAsync(entidade, formato);
            (string? contentType, string? ext) = formato.ToLower() == "csv"
                ? ("text/csv", "csv")
                : ("application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", "xlsx");
            return File(bytes, contentType, $"modelo_{entidade}.{ext}");
        }

        private static async Task<(Stream stream, string formato)> ValidarArquivo(IFormFile? arquivo) {
            if (arquivo is null || arquivo.Length == 0)
                throw new ArgumentException("Arquivo não enviado ou vazio.");

            string extensao = Path.GetExtension(arquivo.FileName).ToLower();
            string formato = extensao switch {
                ".xlsx" => "xlsx",
                ".csv" => "csv",
                _ => throw new ArgumentException("Formato não suportado. Envie .xlsx ou .csv.")
            };

            var stream = new MemoryStream();
            await arquivo.CopyToAsync(stream);
            stream.Position = 0;
            return (stream, formato);
        }
    }
}
