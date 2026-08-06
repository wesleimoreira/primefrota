using Application.DTOs.Custos;
using Application.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace API.Controllers {
    [ApiController]
    [Route("api/[controller]")]
    [Authorize(Roles = "Admin,Administrativo")]
    public class CustosController(ICustoService service) : ControllerBase {
        [HttpGet("veiculo/{id:guid}")]
        public async Task<IActionResult> GetCustoVeiculo(Guid id, [FromQuery] DateTime dataInicio, [FromQuery] DateTime dataFim) {
            CustoVeiculoDetalhadoDto result = await service.GetCustoVeiculoAsync(id, dataInicio, dataFim);
            return Ok(result);
        }

        [HttpGet("frota")]
        public async Task<IActionResult> GetCustoFrota([FromQuery] DateTime dataInicio, [FromQuery] DateTime dataFim) {
            CustoFrotaDto result = await service.GetCustoFrotaAsync(dataInicio, dataFim);
            return Ok(result);
        }

        [HttpGet("comparativo")]
        public async Task<IActionResult> GetComparativo([FromQuery] DateTime dataInicio, [FromQuery] DateTime dataFim) {
            CustoComparativoDto result = await service.GetComparativoAsync(dataInicio, dataFim);
            return Ok(result);
        }

        [HttpGet("historico")]
        public async Task<IActionResult> GetHistorico([FromQuery] int meses = 6) {
            CustoHistoricoDto result = await service.GetHistoricoAsync(meses);
            return Ok(result);
        }
    }
}
