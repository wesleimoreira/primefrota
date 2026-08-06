using Application.DTOs.Alertas;
using Application.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace API.Controllers {
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class AlertasController(IAlertaService service) : ControllerBase {
        [HttpGet]
        [Authorize(Roles = "Admin,Administrativo")]
        public async Task<IActionResult> GetPendentes() {
            IEnumerable<AlertaResponseDto> result = await service.GetPendentesAsync();
            return Ok(result);
        }

        [HttpGet("todos")]
        [Authorize(Roles = "Admin,Administrativo")]
        public async Task<IActionResult> GetAll() {
            IEnumerable<AlertaResponseDto> result = await service.GetAllAsync();
            return Ok(result);
        }

        [HttpGet("veiculo/{veiculoId:guid}")]
        [Authorize(Roles = "Admin,Administrativo")]
        public async Task<IActionResult> GetByVeiculo(Guid veiculoId) {
            IEnumerable<AlertaResponseDto> result = await service.GetByVeiculoIdAsync(veiculoId);
            return Ok(result);
        }

        [HttpGet("motorista/{motoristaId:guid}")]
        [Authorize(Roles = "Admin,Administrativo")]
        public async Task<IActionResult> GetByMotorista(Guid motoristaId) {
            IEnumerable<AlertaResponseDto> result = await service.GetByMotoristaIdAsync(motoristaId);
            return Ok(result);
        }

        [HttpPost("{id:guid}/lido")]
        [Authorize(Roles = "Admin,Administrativo")]
        public async Task<IActionResult> MarcarComoLido(Guid id) {
            await service.MarcarComoLidoAsync(id);
            return NoContent();
        }

        [HttpPost("marcar-todos-lidos")]
        [Authorize(Roles = "Admin,Administrativo")]
        public async Task<IActionResult> MarcarTodosComoLidos() {
            await service.MarcarTodosComoLidosAsync();
            return NoContent();
        }
    }
}
