using Application.DTOs.Pneus;
using Application.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace API.Controllers {
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class PneusController(IPneuService service) : ControllerBase {
        [HttpGet]
        [Authorize(Roles = "Admin,Administrativo")]
        public async Task<IActionResult> GetAll() {
            IEnumerable<PneuResponseDto> result = await service.GetAllAsync();
            return Ok(result);
        }

        [HttpGet("{id:guid}")]
        [Authorize(Roles = "Admin,Administrativo")]
        public async Task<IActionResult> GetById(Guid id) {
            PneuResponseDto? result = await service.GetByIdAsync(id);
            if (result == null) {
                return NotFound();
            }

            return Ok(result);
        }

        [HttpGet("veiculo/{veiculoId:guid}")]
        [Authorize(Roles = "Admin,Administrativo")]
        public async Task<IActionResult> GetByVeiculo(Guid veiculoId) {
            IEnumerable<PneuResponseDto> result = await service.GetByVeiculoIdAsync(veiculoId);
            return Ok(result);
        }

        [HttpGet("estoque")]
        [Authorize(Roles = "Admin,Administrativo")]
        public async Task<IActionResult> GetEmEstoque() {
            IEnumerable<PneuResponseDto> result = await service.GetEmEstoqueAsync();
            return Ok(result);
        }

        [HttpPost]
        [Authorize(Roles = "Admin,Administrativo")]
        public async Task<IActionResult> Create([FromBody] CreatePneuDto dto) {
            PneuResponseDto result = await service.CreateAsync(dto);
            return CreatedAtAction(nameof(GetById), new { id = result.Id }, result);
        }

        [HttpPost("{id:guid}/instalar")]
        [Authorize(Roles = "Admin,Administrativo")]
        public async Task<IActionResult> Instalar(Guid id, [FromBody] InstalarPneuDto dto) {
            await service.InstalarAsync(id, dto);
            return NoContent();
        }

        [HttpPost("{id:guid}/remover")]
        [Authorize(Roles = "Admin,Administrativo")]
        public async Task<IActionResult> Remover(Guid id) {
            await service.RemoverAsync(id);
            return NoContent();
        }

        [HttpPost("{id:guid}/descartar")]
        [Authorize(Roles = "Admin,Administrativo")]
        public async Task<IActionResult> Descartar(Guid id) {
            await service.DescartarAsync(id);
            return NoContent();
        }

        [HttpPost("veiculo/{veiculoId:guid}/rodizio")]
        [Authorize(Roles = "Admin,Administrativo")]
        public async Task<IActionResult> Rodizio(Guid veiculoId, [FromBody] RodizioPneuDto dto) {
            await service.RodizioAsync(veiculoId, dto);
            return NoContent();
        }

        [HttpDelete("{id:guid}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Delete(Guid id) {
            await service.DeleteAsync(id);
            return NoContent();
        }
    }
}
