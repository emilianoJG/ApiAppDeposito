using ApiAppDeposito.Features.Baja.Models;
using ApiAppDeposito.Features.Baja.Services;
using Microsoft.AspNetCore.Mvc;

namespace ApiAppDeposito.Features.Baja.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class BajaController : ControllerBase
    {
        private readonly ILogger<BajaController> _logger;
        private readonly IBajaService _bajaService;

        public BajaController(ILogger<BajaController> logger, IBajaService bajaService) 
        {
            _logger = logger;
            _bajaService = bajaService;
        }

        [HttpGet("ObtenerBulto")]
        public async Task<IActionResult> ObtenerBulto(string codigo)
        {
            try
            {
                int codigoBulto = Convert.ToInt32(codigo);
                var (bulto, error) = await _bajaService.ObtenerBulto(codigoBulto);
                if (error != null)
                {
                    _logger.LogWarning("Bulto {Codigo} no válido en BAJA. Motivo: {Motivo}", codigo, error);
                    return BadRequest(new { mensaje = error });
                }
                if (bulto == null)
                {
                    _logger.LogError("Bulto {Codigo}: Servicio devolvió null sin error en BAJA", codigo);
                    return BadRequest(new { mensaje = "No se pudo obtener el bulto." });
                }
                return Ok(bulto);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex,
                   "El Nº de Bulto {Codigo} no corresponde a un codigo valido", codigo);
                return StatusCode(500, new { message = "El codigo insertado no corresponde a un Bulto" });
            }
        }

        [HttpPost("Cierre")]
        public async Task<IActionResult> CierreBaja([FromBody] BajaRequest request)
        {
            try
            {
                if (request == null || request.Bultos == null || !request.Bultos.Any())
                    return BadRequest("No se recibieron bultos.");

                _logger.LogInformation("Iniciando Cierre de Baja. Operador: {Operador}", request.Operador);
                
                var depositos3 = await _bajaService.CierreBaja(request);
                if (depositos3 == null)
                    return BadRequest(new { success = false, message = "Error al dar de BAJA en SQL" });               

                return Ok(new { success = true });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error inesperado en CIERRE DE BAJA. Posible bloqueo de BULTO.DBF. Operador: {Operador}", request.Operador);
                return StatusCode(500, new { message = "Error al Cerrar la Baja. Ver con Sistemas." });
            }
        }

    }
}
