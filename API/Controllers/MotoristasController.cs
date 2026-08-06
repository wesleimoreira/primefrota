using System.Security.Claims;
using Application.DTOs.Motoristas;
using Application.DTOs.Multas;
using Application.DTOs.Score;
using Application.DTOs.Viagens;
using Application.Interfaces;
using Infrastructure.Data;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace API.Controllers {
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class MotoristasController(
        IMotoristaService service,
        IScoreService scoreService,
        AppDbContext dbContext) : ControllerBase {

        [HttpGet]
        [Authorize(Roles = "Admin,Administrativo")]
        public async Task<IActionResult> GetAll() {
            IEnumerable<MotoristaResponseDto> result = await service.GetAllAsync();
            return Ok(result);
        }

        [HttpGet("{id:guid}")]
        [Authorize(Roles = "Admin,Administrativo")]
        public async Task<IActionResult> GetById(Guid id) {
            MotoristaResponseDto? result = await service.GetByIdAsync(id);
            if (result == null) return NotFound();
            return Ok(result);
        }

        [HttpPost]
        [Authorize(Roles = "Admin,Administrativo")]
        public async Task<IActionResult> Create([FromBody] CreateMotoristaDto dto) {
            MotoristaResponseDto result = await service.CreateAsync(dto);
            return CreatedAtAction(nameof(GetById), new { id = result.Id }, result);
        }

        [HttpPut("{id:guid}")]
        [Authorize(Roles = "Admin,Administrativo")]
        public async Task<IActionResult> Update(Guid id, [FromBody] UpdateMotoristaDto dto) {
            await service.UpdateAsync(id, dto);
            return NoContent();
        }

        [HttpDelete("{id:guid}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Delete(Guid id) {
            await service.DesativarAsync(id);
            return NoContent();
        }

        // ── Endpoints "Eu Motorista" ──────────────────────────────────────

        /// <summary>Perfil do motorista logado — lê o claim "motoristaId" do JWT.</summary>
        [HttpGet("meu-perfil")]
        [Authorize(Roles = "Motorista")]
        public async Task<IActionResult> GetMeuPerfil() {
            Guid? id = GetMotoristaId();
            if (id == null)
                return BadRequest(new { error = "Usuário não vinculado a um perfil de motorista." });

            MotoristaResponseDto? result = await service.GetByIdAsync(id.Value);
            if (result == null) return NotFound();
            return Ok(result);
        }

        /// <summary>Score do motorista logado.</summary>
        [HttpGet("meu-score")]
        [Authorize(Roles = "Motorista")]
        public async Task<IActionResult> GetMeuScore() {
            Guid? id = GetMotoristaId();
            if (id == null)
                return BadRequest(new { error = "Usuário não vinculado a um perfil de motorista." });

            ScoreMotoristaDto? result = await scoreService.GetScoreMotoristaAsync(id.Value);
            return Ok(result);
        }

        /// <summary>Últimas 30 viagens do motorista logado, sem expor dados de outros motoristas.</summary>
        [HttpGet("minhas-viagens")]
        [Authorize(Roles = "Motorista")]
        public async Task<IActionResult> GetMinhasViagens() {
            Guid? id = GetMotoristaId();
            if (id == null)
                return BadRequest(new { error = "Usuário não vinculado a um perfil de motorista." });

            // EmpresaId filter já aplicado via global query filter do AppDbContext
            List<ViagemResponseDto> viagens = await dbContext.Viagens
                .Where(v => v.MotoristaId == id.Value)
                .OrderByDescending(v => v.DataSaida)
                .Take(30)
                .Select(v => new ViagemResponseDto(
                    v.Id,
                    v.VeiculoId,
                    v.Veiculo!.Placa,
                    v.MotoristaId,
                    v.Motorista!.Nome,
                    v.Origem,
                    v.Destino,
                    v.DataSaida,
                    v.DataChegada,
                    v.KmSaida,
                    v.KmChegada,
                    v.Observacoes,
                    v.Status,
                    v.DistanciaPercorrida,
                    v.CreatedAt,
                    v.UpdatedAt))
                .ToListAsync();

            return Ok(viagens);
        }

        /// <summary>Multas do motorista logado, sem expor dados de outros motoristas.</summary>
        [HttpGet("minhas-multas")]
        [Authorize(Roles = "Motorista")]
        public async Task<IActionResult> GetMinhasMultas() {
            Guid? id = GetMotoristaId();
            if (id == null)
                return BadRequest(new { error = "Usuário não vinculado a um perfil de motorista." });

            List<MultaResponseDto> multas = await dbContext.Multas
                .Where(m => m.MotoristaId == id.Value)
                .OrderByDescending(m => m.DataOcorrencia)
                .Select(m => new MultaResponseDto(
                    m.Id,
                    m.VeiculoId,
                    m.Veiculo!.Placa,
                    m.MotoristaId,
                    m.Motorista!.Nome,
                    m.DataOcorrencia,
                    m.Descricao,
                    m.Local,
                    m.Valor,
                    m.Pontos,
                    m.Paga,
                    m.CreatedAt,
                    m.UpdatedAt))
                .ToListAsync();

            return Ok(multas);
        }

        private Guid? GetMotoristaId() {
            string? claim = User.FindFirstValue("motoristaId");
            return Guid.TryParse(claim, out var id) ? id : null;
        }
    }
}
