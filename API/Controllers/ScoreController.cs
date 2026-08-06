using API.Authorization;
using Application.DTOs.Score;
using Application.Interfaces;
using Domain.Enums;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace API.Controllers {
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    [RequirePlan(TipoPlano.Profissional)]
    public class ScoreController(IScoreService service) : ControllerBase {
        [HttpPost("viagem/{viagemId:guid}/calcular")]
        [Authorize(Roles = "Admin,Administrativo")]
        public async Task<IActionResult> CalcularScore(Guid viagemId) {
            PontuacaoViagemDto? result = await service.CalcularScoreViagemAsync(viagemId);
            if (result == null) return NotFound();
            return Ok(result);
        }

        [HttpGet("motorista/{motoristaId:guid}")]
        [Authorize(Roles = "Admin,Administrativo")]
        public async Task<IActionResult> GetScoreMotorista(Guid motoristaId) {
            ScoreMotoristaDto? result = await service.GetScoreMotoristaAsync(motoristaId);
            if (result == null) return NotFound();
            return Ok(result);
        }

        [HttpGet("ranking")]
        [Authorize(Roles = "Admin,Administrativo")]
        public async Task<IActionResult> GetRanking() {
            List<RankingMotoristaDto> result = await service.GetRankingAsync();
            return Ok(result);
        }
    }
}
