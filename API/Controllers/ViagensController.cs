using Application.DTOs.Viagens;
using Application.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace API.Controllers {
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class ViagensController(IViagemService service) : ControllerBase {
        [HttpGet]
        [Authorize(Roles = "Admin,Administrativo")]
        public async Task<IActionResult> GetAll() {
            IEnumerable<ViagemResponseDto> result = await service.GetAllAsync();
            return Ok(result);
        }

        [HttpGet("{id:guid}")]
        [Authorize(Roles = "Admin,Administrativo")]
        public async Task<IActionResult> GetById(Guid id) {
            ViagemResponseDto? result = await service.GetByIdAsync(id);
            if (result == null) {
                return NotFound();
            }

            return Ok(result);
        }

        [HttpPost]
        [Authorize(Roles = "Admin,Administrativo")]
        public async Task<IActionResult> Create([FromBody] CreateViagemDto dto) {
            ViagemResponseDto result = await service.CreateAsync(dto);
            return CreatedAtAction(nameof(GetById), new { id = result.Id }, result);
        }

        [HttpPost("{id:guid}/finalizar")]
        [Authorize(Roles = "Admin,Administrativo")]
        public async Task<IActionResult> Finalizar(Guid id, [FromBody] FinalizarViagemDto dto) {
            await service.FinalizarAsync(id, dto);
            return NoContent();
        }

        [HttpPost("{id:guid}/cancelar")]
        [Authorize(Roles = "Admin,Administrativo")]
        public async Task<IActionResult> Cancelar(Guid id) {
            await service.CancelarAsync(id);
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
