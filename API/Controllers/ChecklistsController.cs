using Application.DTOs.Checklists;
using Application.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace API.Controllers {
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class ChecklistsController(IChecklistService service) : ControllerBase {
        [HttpGet]
        [Authorize(Roles = "Admin,Administrativo")]
        public async Task<IActionResult> GetAll() {
            IEnumerable<ChecklistResponseDto> result = await service.GetAllAsync();
            return Ok(result);
        }

        [HttpGet("{id:guid}")]
        [Authorize(Roles = "Admin,Administrativo")]
        public async Task<IActionResult> GetById(Guid id) {
            ChecklistResponseDto? result = await service.GetByIdAsync(id);
            if (result == null) {
                return NotFound();
            }

            return Ok(result);
        }

        [HttpGet("veiculo/{veiculoId:guid}")]
        [Authorize(Roles = "Admin,Administrativo")]
        public async Task<IActionResult> GetByVeiculo(Guid veiculoId) {
            IEnumerable<ChecklistResponseDto> result = await service.GetByVeiculoIdAsync(veiculoId);
            return Ok(result);
        }

        [HttpGet("viagem/{viagemId:guid}")]
        [Authorize(Roles = "Admin,Administrativo")]
        public async Task<IActionResult> GetByViagem(Guid viagemId) {
            IEnumerable<ChecklistResponseDto> result = await service.GetByViagemIdAsync(viagemId);
            return Ok(result);
        }

        [HttpPost]
        [Authorize(Roles = "Admin,Administrativo")]
        public async Task<IActionResult> Create([FromBody] CreateChecklistDto dto) {
            ChecklistResponseDto result = await service.CreateAsync(dto);
            return CreatedAtAction(nameof(GetById), new { id = result.Id }, result);
        }

        [HttpPatch("{id:guid}/respostas/{respostaId:guid}")]
        [Authorize(Roles = "Admin,Administrativo")]
        public async Task<IActionResult> MarcarResposta(Guid id, Guid respostaId, [FromBody] bool conforme) {
            ChecklistResponseDto result = await service.MarcarRespostaAsync(id, respostaId, conforme);
            return Ok(result);
        }

        [HttpPost("{id:guid}/finalizar")]
        [Authorize(Roles = "Admin,Administrativo")]
        public async Task<IActionResult> Finalizar(Guid id) {
            ChecklistResponseDto result = await service.FinalizarAsync(id);
            return Ok(result);
        }

        [HttpDelete("{id:guid}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Delete(Guid id) {
            await service.DeleteAsync(id);
            return NoContent();
        }
    }
}
