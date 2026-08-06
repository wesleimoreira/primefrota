using API.Authorization;
using API.Hubs;
using Application.DTOs.GPS;
using Application.Interfaces;
using Domain.Enums;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.SignalR;

namespace API.Controllers {
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    [RequirePlan(TipoPlano.Essencial)]
    public class RastreamentoController(
        IRastreamentoService service,
        IHubContext<RastreamentoHub> hubContext) : ControllerBase {
        [HttpPost("viagem/{viagemId:guid}/ponto")]
        [Authorize(Roles = "Admin,Administrativo")]
        public async Task<IActionResult> RegistrarPonto(Guid viagemId, [FromBody] RegistrarPontoGPSDto dto) {
            await service.RegistrarPontoAsync(viagemId, dto);
            await NotificarPosicaoAsync(viagemId);
            return NoContent();
        }

        [HttpPost("viagem/{viagemId:guid}/pontos")]
        [Authorize(Roles = "Admin,Administrativo")]
        public async Task<IActionResult> RegistrarPontosEmLote(Guid viagemId, [FromBody] IEnumerable<RegistrarPontoGPSDto> pontos) {
            await service.RegistrarPontosEmLoteAsync(viagemId, pontos);
            await NotificarPosicaoAsync(viagemId);
            return NoContent();
        }

        [HttpGet("viagem/{viagemId:guid}/rota")]
        [Authorize(Roles = "Admin,Administrativo")]
        public async Task<IActionResult> GetRotaViagem(Guid viagemId) {
            RotaViagemDto? result = await service.GetRotaViagemAsync(viagemId);
            if (result == null) return NotFound();
            return Ok(result);
        }

        [HttpGet("veiculos/posicoes")]
        [Authorize(Roles = "Admin,Administrativo")]
        public async Task<IActionResult> GetPosicoesTodosVeiculos() {
            IEnumerable<PosicaoVeiculoDto> result = await service.GetPosicoesTodosVeiculosAsync();
            return Ok(result);
        }

        [HttpGet("veiculo/{veiculoId:guid}/posicao")]
        [Authorize(Roles = "Admin,Administrativo")]
        public async Task<IActionResult> GetPosicaoVeiculo(Guid veiculoId) {
            PosicaoVeiculoDto? result = await service.GetPosicaoVeiculoAsync(veiculoId);
            if (result == null) return NotFound();
            return Ok(result);
        }

        private async Task NotificarPosicaoAsync(Guid viagemId) {
            RotaViagemDto? rota = await service.GetRotaViagemAsync(viagemId);
            if (rota == null) return;

            IEnumerable<PosicaoVeiculoDto> posicoes = await service.GetPosicoesTodosVeiculosAsync();
            foreach (PosicaoVeiculoDto p in posicoes) {
                await hubContext.Clients.All.SendAsync("AtualizarPosicaoVeiculo", p);
            }
        }
    }
}
