using Application.DTOs.Admin;
using Application.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace API.Controllers {
    [ApiController]
    [Route("api/[controller]")]
    [Authorize(Roles = "Master")]
    public class AdminController(IAdminService adminService, IPixService pixService) : ControllerBase {
        [HttpGet("empresas")]
        public async Task<IActionResult> GetEmpresas() =>
            Ok(await adminService.GetAllEmpresasAsync());

        [HttpGet("empresas/{id:guid}")]
        public async Task<IActionResult> GetEmpresa(Guid id) {
            var empresa = await adminService.GetEmpresaAsync(id);
            return empresa is null ? NotFound() : Ok(empresa);
        }

        [HttpPut("empresas/{id:guid}/plano")]
        public async Task<IActionResult> AlterarPlano(Guid id, [FromBody] AlterarPlanoAdminDto dto) {
            await adminService.AlterarPlanoAsync(id, dto);
            return Ok(new { message = "Plano atualizado com sucesso." });
        }

        [HttpPut("empresas/{id:guid}/limites")]
        public async Task<IActionResult> DefinirLimites(Guid id, [FromBody] DefinirLimitesExtrasDto dto) {
            await adminService.DefinirLimitesExtrasAsync(id, dto);
            return Ok(new { message = "Limites atualizados com sucesso." });
        }

        [HttpPut("empresas/{id:guid}/reativar")]
        public async Task<IActionResult> Reativar(Guid id) {
            await adminService.ReativarAsync(id);
            return Ok(new { message = "Empresa reativada com sucesso." });
        }

        [HttpPut("empresas/{id:guid}/suspender")]
        public async Task<IActionResult> Suspender(Guid id) {
            await adminService.SuspenderAsync(id);
            return Ok(new { message = "Empresa suspensa com sucesso." });
        }

        [HttpPut("empresas/{id:guid}/cancelar")]
        public async Task<IActionResult> Cancelar(Guid id) {
            await adminService.CancelarAsync(id);
            return Ok(new { message = "Empresa cancelada com sucesso." });
        }

        [HttpPost("empresas/{id:guid}/pagamentos/{pagId:guid}/confirmar")]
        public async Task<IActionResult> ConfirmarPagamento(Guid id, Guid pagId) {
            await adminService.ConfirmarPagamentoAsync(id, pagId);
            return Ok(new { message = "Pagamento confirmado e plano ativado." });
        }

        [HttpPost("pix")]
        public IActionResult GerarPix([FromBody] PixRequestDto dto) =>
            Ok(pixService.Gerar(dto.Valor, dto.Descricao));
    }
}
