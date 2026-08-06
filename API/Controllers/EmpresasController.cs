using Application.DTOs.Admin;
using Application.DTOs.Empresas;
using Application.DTOs.Pagamentos;
using Application.Interfaces;
using Domain.Exceptions;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace API.Controllers {
    [ApiController]
    [Route("api/[controller]")]
    public class EmpresasController(IEmpresaService empresaService, IPixService pixService) : ControllerBase {
        /// <summary>
        /// Self-service registration: creates a company and its Admin user.
        /// </summary>
        [HttpPost("registrar")]
        [AllowAnonymous]
        public async Task<IActionResult> Registrar([FromBody] CadastrarEmpresaDto dto) {
            try {
                EmpresaResponseDto empresa = await empresaService.CadastrarAsync(dto);
                return Ok(new { message = "Empresa cadastrada com sucesso. Faça login para começar.", empresa });
            }
            catch (DomainException ex) {
                return BadRequest(new { error = ex.Message });
            }
        }

        /// <summary>
        /// Returns the authenticated user's company profile.
        /// </summary>
        [HttpGet("minha")]
        [Authorize]
        public async Task<IActionResult> GetMinha() {
            try {
                EmpresaResponseDto empresa = await empresaService.GetMinhaEmpresaAsync();
                return Ok(empresa);
            }
            catch (DomainException ex) {
                return NotFound(new { error = ex.Message });
            }
        }

        /// <summary>
        /// Updates the company profile (name, logo, colors).
        /// </summary>
        /// <summary>
        /// Self-service plan change. Does not alter expiry date — billing happens on next PIX.
        /// </summary>
        [HttpPut("minha/plano")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> AlterarMeuPlano([FromBody] AlterarPlanoClienteDto dto) {
            try {
                await empresaService.AlterarPlanoClienteAsync(dto);
                return NoContent();
            }
            catch (DomainException ex) {
                return BadRequest(new { error = ex.Message });
            }
        }

        [HttpPut("minha/perfil")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> AtualizarPerfil([FromBody] AtualizarPerfilEmpresaDto dto) {
            try {
                await empresaService.AtualizarPerfilAsync(dto);
                return NoContent();
            }
            catch (DomainException ex) {
                return BadRequest(new { error = ex.Message });
            }
        }

        /// <summary>
        /// Uploads the company logo. Accepts JPG, PNG, GIF or WEBP up to 2 MB.
        /// Stored at: uploads/logos/{empresaId}/{guid}.ext
        /// </summary>
        [HttpPost("minha/logo")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> UploadLogo(IFormFile arquivo) {
            if (arquivo is null || arquivo.Length == 0)
                return BadRequest(new { error = "Nenhum arquivo enviado." });

            try {
                using Stream stream = arquivo.OpenReadStream();
                string logoUrl = await empresaService.UploadLogoAsync(stream, arquivo.FileName, arquivo.Length);
                return Ok(new { logoUrl });
            }
            catch (DomainException ex) {
                return BadRequest(new { error = ex.Message });
            }
        }

        /// <summary>
        /// Returns the payment history for the authenticated company.
        /// </summary>
        [HttpGet("minha/pagamentos")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> GetPagamentos() {
            IEnumerable<PagamentoResponseDto> pagamentos = await empresaService.GetPagamentosAsync();
            return Ok(pagamentos);
        }

        /// <summary>
        /// Generates a PIX QR code for the authenticated company (plan renewal).
        /// </summary>
        [HttpPost("minha/pix")]
        [Authorize(Roles = "Admin")]
        public IActionResult GerarPix([FromBody] PixRequestDto dto) =>
            Ok(pixService.Gerar(dto.Valor, dto.Descricao));

        /// <summary>
        /// Generates a PIX QR code without authentication — used on the post-registration screen.
        /// </summary>
        [HttpPost("pix-publico")]
        [AllowAnonymous]
        public IActionResult GerarPixPublico([FromBody] PixRequestDto dto) =>
            Ok(pixService.Gerar(dto.Valor, dto.Descricao));
    }
}
