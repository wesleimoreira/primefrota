using Application.DTOs.Abastecimentos;
using Application.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace API.Controllers {
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class AbastecimentosController(IAbastecimentoService service) : ControllerBase {
        [HttpGet]
        [Authorize(Roles = "Admin,Administrativo")]
        public async Task<IActionResult> GetAll() {
            IEnumerable<AbastecimentoResponseDto> result = await service.GetAllAsync();
            return Ok(result);
        }

        [HttpGet("{id:guid}")]
        [Authorize(Roles = "Admin,Administrativo")]
        public async Task<IActionResult> GetById(Guid id) {
            AbastecimentoResponseDto? result = await service.GetByIdAsync(id);
            if (result == null) {
                return NotFound();
            }

            return Ok(result);
        }

        [HttpPost]
        [Authorize(Roles = "Admin,Administrativo")]
        public async Task<IActionResult> Create([FromBody] CreateAbastecimentoDto dto) {
            AbastecimentoResponseDto result = await service.CreateAsync(dto);
            return CreatedAtAction(nameof(GetById), new { id = result.Id }, result);
        }

        [HttpDelete("{id:guid}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Delete(Guid id) {
            await service.DeleteAsync(id);
            return NoContent();
        }
    }
}
