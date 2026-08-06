using API.Authorization;
using Application.DTOs.Integracoes;
using Application.Interfaces;
using Domain.Enums;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace API.Controllers {
    [ApiController]
    [Route("api/integracoes")]
    [Authorize(Roles = "Admin")]
    [RequirePlan(TipoPlano.Profissional)]
    public class IntegracaoConfigController(IIntegracaoConfigService service) : ControllerBase {
        [HttpGet]
        public async Task<IActionResult> GetAll() {
            try {
                List<ConfiguracaoIntegracaoDto> result = await service.GetAllAsync();
                return Ok(result);
            }
            catch (Exception ex) {
                return StatusCode(500, new { erro = "Erro ao buscar integrações", detalhe = ex.Message });
            }
        }

        [HttpGet("{tipo}")]
        public async Task<IActionResult> GetByTipo(TipoIntegracao tipo) {
            try {
                ConfiguracaoIntegracaoDto? result = await service.GetByTipoAsync(tipo);
                if (result == null) return NotFound(new { erro = $"Integração '{tipo}' não encontrada" });
                return Ok(result);
            }
            catch (Exception ex) {
                return StatusCode(500, new { erro = "Erro ao buscar integração", detalhe = ex.Message });
            }
        }

        [HttpPut]
        public async Task<IActionResult> Salvar([FromBody] SalvarIntegracaoDto dto) {
            try {
                if (dto == null)
                    return BadRequest(new { erro = "Dados de integração inválidos" });

                if (string.IsNullOrWhiteSpace(dto.Provedor))
                    return BadRequest(new { erro = "Provedor é obrigatório" });

                if (dto.Configuracoes == null)
                    return BadRequest(new { erro = "Configurações não podem ser nulas" });

                await service.SalvarAsync(dto);
                return Ok(new { mensagem = "Integração salva com sucesso" });
            }
            catch (Domain.Exceptions.DomainException ex) {
                return BadRequest(new { erro = ex.Message });
            }
            catch (Exception ex) {
                return StatusCode(500, new { erro = "Erro ao salvar integração", detalhe = ex.Message });
            }
        }

        [HttpPost("{tipo}/testar")]
        public async Task<IActionResult> Testar(TipoIntegracao tipo) {
            try {
                TesteIntegracaoResultDto result = await service.TestarConexaoAsync(tipo);
                return Ok(result);
            }
            catch (Exception ex) {
                return StatusCode(500, new { erro = "Erro ao testar integração", detalhe = ex.Message });
            }
        }
    }
}
