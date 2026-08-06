using API.DTOs;
using Application.DTOs.Manutencoes;
using Application.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace API.Controllers {
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class ManutencoesController(IManutencaoService service) : ControllerBase {
        [HttpGet]
        [Authorize(Roles = "Admin,Administrativo")]
        public async Task<IActionResult> GetAll() {
            IEnumerable<ManutencaoResponseDto> result = await service.GetAllAsync();
            return Ok(result);
        }

        [HttpGet("{id:guid}")]
        [Authorize(Roles = "Admin,Administrativo")]
        public async Task<IActionResult> GetById(Guid id) {
            ManutencaoResponseDto? result = await service.GetByIdAsync(id);
            if (result == null) {
                return NotFound();
            }

            return Ok(result);
        }

        [HttpPost]
        [Authorize(Roles = "Admin,Administrativo")]
        public async Task<IActionResult> Create([FromBody] CreateManutencaoDto dto) {
            ManutencaoResponseDto result = await service.CreateAsync(dto);
            return CreatedAtAction(nameof(GetById), new { id = result.Id }, result);
        }

        [HttpPost("{id:guid}/finalizar")]
        [Authorize(Roles = "Admin,Administrativo")]
        public async Task<IActionResult> Finalizar(Guid id, [FromBody] FinalizarManutencaoDto dto) {
            await service.FinalizarAsync(id, dto.DataSaida, dto.CustoFinal);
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
