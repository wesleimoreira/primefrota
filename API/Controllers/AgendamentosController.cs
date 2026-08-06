using Application.DTOs.Agendamentos;
using Application.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace API.Controllers {
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class AgendamentosController(IAgendamentoManutencaoService service) : ControllerBase {
        [HttpGet]
        [Authorize(Roles = "Admin,Administrativo")]
        public async Task<IActionResult> GetAll() {
            IEnumerable<AgendamentoResponseDto> result = await service.GetAllAsync();
            return Ok(result);
        }

        [HttpGet("{id:guid}")]
        [Authorize(Roles = "Admin,Administrativo")]
        public async Task<IActionResult> GetById(Guid id) {
            AgendamentoResponseDto? result = await service.GetByIdAsync(id);
            if (result == null) {
                return NotFound();
            }

            return Ok(result);
        }

        [HttpGet("vencidos")]
        [Authorize(Roles = "Admin,Administrativo")]
        public async Task<IActionResult> GetVencidos() {
            IEnumerable<AgendamentoResponseDto> result = await service.GetVencidosAsync();
            return Ok(result);
        }

        [HttpPost]
        [Authorize(Roles = "Admin,Administrativo")]
        public async Task<IActionResult> Create([FromBody] CreateAgendamentoDto dto) {
            AgendamentoResponseDto result = await service.CreateAsync(dto);
            return CreatedAtAction(nameof(GetById), new { id = result.Id }, result);
        }

        [HttpPut("{id:guid}")]
        [Authorize(Roles = "Admin,Administrativo")]
        public async Task<IActionResult> Update(Guid id, [FromBody] UpdateAgendamentoDto dto) {
            await service.UpdateAsync(id, dto);
            return NoContent();
        }

        [HttpPost("{id:guid}/ativar")]
        [Authorize(Roles = "Admin,Administrativo")]
        public async Task<IActionResult> Ativar(Guid id) {
            await service.AtivarAsync(id);
            return NoContent();
        }

        [HttpPost("{id:guid}/desativar")]
        [Authorize(Roles = "Admin,Administrativo")]
        public async Task<IActionResult> Desativar(Guid id) {
            await service.DesativarAsync(id);
            return NoContent();
        }

        [HttpPost("{id:guid}/registrar-execucao")]
        [Authorize(Roles = "Admin,Administrativo")]
        public async Task<IActionResult> RegistrarExecucao(Guid id, [FromBody] RegistrarExecucaoDto dto) {
            await service.RegistrarExecucaoAsync(id, dto);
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
