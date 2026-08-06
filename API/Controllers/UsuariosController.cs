using Application.DTOs.Usuarios;
using Application.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace API.Controllers {
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class UsuariosController(IUsuarioService usuarioService) : ControllerBase {
        [HttpGet]
        [Authorize(Roles = "Admin,Administrativo")]
        public async Task<IActionResult> GetAll() {
            IEnumerable<UsuarioResponseDto> usuarios = await usuarioService.GetAllAsync();
            return Ok(usuarios);
        }

        [HttpGet("{id}")]
        [Authorize(Roles = "Admin,Administrativo")]
        public async Task<IActionResult> GetById(string id) {
            UsuarioResponseDto? usuario = await usuarioService.GetByIdAsync(id);
            if (usuario is null)
                return NotFound(new { error = "Usuário não encontrado." });
            return Ok(usuario);
        }

        [HttpPost]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Create([FromBody] CreateUsuarioDto dto) {
            UsuarioResponseDto usuario = await usuarioService.CreateAsync(dto);
            return CreatedAtAction(nameof(GetById), new { id = usuario.Id }, usuario);
        }

        [HttpPut("{id}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Update(string id, [FromBody] UpdateUsuarioDto dto) {
            await usuarioService.UpdateAsync(id, dto);
            return NoContent();
        }

        [HttpPatch("{id}/desativar")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Desativar(string id) {
            await usuarioService.DesativarAsync(id);
            return NoContent();
        }

        [HttpPatch("{id}/ativar")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Ativar(string id) {
            await usuarioService.AtivarAsync(id);
            return NoContent();
        }

        [HttpDelete("{id}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Delete(string id) {
            await usuarioService.DeleteAsync(id);
            return NoContent();
        }
    }
}
