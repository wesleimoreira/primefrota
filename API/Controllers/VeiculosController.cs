using API.DTOs;
using Application.DTOs.Veiculos;
using Application.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace API.Controllers {
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class VeiculosController(IVeiculoService service) : ControllerBase {
        [HttpGet]
        [Authorize(Roles = "Admin,Administrativo")]
        public async Task<IActionResult> GetAll() {
            IEnumerable<VeiculoResponseDto> result = await service.GetAllAsync();
            return Ok(result);
        }

        [HttpGet("{id:guid}")]
        [Authorize(Roles = "Admin,Administrativo")]
        public async Task<IActionResult> GetById(Guid id) {
            VeiculoResponseDto? result = await service.GetByIdAsync(id);
            if (result == null) {
                return NotFound();
            }

            return Ok(result);
        }

        [HttpPost]
        [Authorize(Roles = "Admin,Administrativo")]
        public async Task<IActionResult> Create([FromBody] CreateVeiculoDto dto) {
            VeiculoResponseDto result = await service.CreateAsync(dto);
            return CreatedAtAction(nameof(GetById), new { id = result.Id }, result);
        }

        [HttpPut("{id:guid}")]
        [Authorize(Roles = "Admin,Administrativo")]
        public async Task<IActionResult> Update(Guid id, [FromBody] UpdateVeiculoDto dto) {
            await service.UpdateAsync(id, dto);
            return NoContent();
        }

        [HttpPut("{id:guid}/documentos")]
        [Authorize(Roles = "Admin,Administrativo")]
        public async Task<IActionResult> AtualizarDocumentos(Guid id, [FromBody] AtualizarDocumentosDto dto) {
            await service.AtualizarDocumentosAsync(id, dto.VencimentoIPVA, dto.VencimentoLicenciamento, dto.VencimentoSeguro);
            return NoContent();
        }

        [HttpDelete("{id:guid}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Delete(Guid id) {
            await service.DesativarAsync(id);
            return NoContent();
        }
    }
}
