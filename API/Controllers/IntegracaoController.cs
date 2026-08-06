using API.Authorization;
using Application.DTOs.External;
using Application.Interfaces.External;
using Domain.Enums;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace API.Controllers {
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    [RequirePlan(TipoPlano.Profissional)]
    public class IntegracaoController(
        IGeocodingService geocodingService,
        IFipeService fipeService,
        IClimaService climaService) : ControllerBase {
        // Geocoding
        [HttpGet("geocode")]
        public async Task<IActionResult> Geocode([FromQuery] string endereco) {
            List<GeocodingResultDto> result = await geocodingService.GeocodeAsync(endereco);
            return Ok(result);
        }

        [HttpGet("geocode/reverso")]
        public async Task<IActionResult> ReverseGeocode([FromQuery] double latitude, [FromQuery] double longitude) {
            ReverseGeocodingResultDto? result = await geocodingService.ReverseGeocodeAsync(latitude, longitude);
            if (result == null) return NotFound();
            return Ok(result);
        }

        // FIPE
        [HttpGet("fipe/marcas")]
        public async Task<IActionResult> GetMarcas([FromQuery] string tipo = "carros") {
            List<FipeMarcaDto> result = await fipeService.GetMarcasAsync(tipo);
            return Ok(result);
        }

        [HttpGet("fipe/marcas/{marcaId:int}/modelos")]
        public async Task<IActionResult> GetModelos(int marcaId, [FromQuery] string tipo = "carros") {
            List<FipeModeloDto> result = await fipeService.GetModelosAsync(tipo, marcaId);
            return Ok(result);
        }

        [HttpGet("fipe/marcas/{marcaId:int}/modelos/{modeloId:int}/anos")]
        public async Task<IActionResult> GetAnos(int marcaId, int modeloId, [FromQuery] string tipo = "carros") {
            List<FipeAnoDto> result = await fipeService.GetAnosAsync(tipo, marcaId, modeloId);
            return Ok(result);
        }

        [HttpGet("fipe/marcas/{marcaId:int}/modelos/{modeloId:int}/anos/{anoId}/valor")]
        public async Task<IActionResult> GetValor(int marcaId, int modeloId, string anoId, [FromQuery] string tipo = "carros") {
            FipeResultDto? result = await fipeService.GetValorAsync(tipo, marcaId, modeloId, anoId);
            if (result == null) return NotFound();
            return Ok(result);
        }

        // Clima
        [HttpGet("clima")]
        public async Task<IActionResult> GetClima([FromQuery] double latitude, [FromQuery] double longitude) {
            PrevisaoClimaDto? result = await climaService.GetPrevisaoAsync(latitude, longitude);
            if (result == null) return NotFound();
            return Ok(result);
        }
    }
}
