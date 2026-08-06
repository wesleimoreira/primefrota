using API.Authorization;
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
    public class RelatoriosController(IRelatorioService service) : ControllerBase {
        [HttpGet("custos-por-veiculo")]
        public async Task<IActionResult> GetCustosPorVeiculo([FromQuery] DateTime dataInicio, [FromQuery] DateTime dataFim) {
            IEnumerable<CustoPorVeiculoDto> result = await service.GetCustosPorVeiculoAsync(dataInicio, dataFim);
            return Ok(result);
        }

        [HttpGet("consumo-medio")]
        public async Task<IActionResult> GetConsumoMedio() {
            IEnumerable<ConsumoMedioDto> result = await service.GetConsumoMedioAsync();
            return Ok(result);
        }

        [HttpGet("multas-por-periodo")]
        public async Task<IActionResult> GetMultasPorPeriodo([FromQuery] DateTime dataInicio, [FromQuery] DateTime dataFim) {
            IEnumerable<MultasPorMotoristaDto> result = await service.GetMultasPorPeriodoAsync(dataInicio, dataFim);
            return Ok(result);
        }

        [HttpGet("documentos-vencendo")]
        public async Task<IActionResult> GetDocumentosVencendo() {
            IEnumerable<DocumentoVencendoDto> result = await service.GetDocumentosVencendoAsync();
            return Ok(result);
        }

        [HttpGet("resumo-frota")]
        public async Task<IActionResult> GetResumoFrota() {
            ResumoFrotaDto result = await service.GetResumoFrotaAsync();
            return Ok(result);
        }
    }
}
