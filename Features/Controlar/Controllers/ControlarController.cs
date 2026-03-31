using ApiAppDeposito.Features.Controlar.Models;
using ApiAppDeposito.Features.Controlar.Services;
using Microsoft.AspNetCore.Mvc;
using System.Text.RegularExpressions;

namespace ApiAppDeposito.Features.Controlar.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ControlarController : ControllerBase
    {
        private readonly ILogger<ControlarController> _logger;
        public readonly IControlarService _controlarService;

        public ControlarController(ILogger<ControlarController> logger, IControlarService controlarService)
        {
            _logger = logger;           
            _controlarService = controlarService;
        }
        
        [HttpGet("BultoPorPosicion")]
        public async Task<IActionResult> ObtenerBultos(string posicion)
        {
            if (string.IsNullOrWhiteSpace(posicion) ||
                !Regex.IsMatch(posicion, @"^[0-9][A-Za-z][0-9]{5,}$"))
            {
                _logger.LogError("Formato de posición inválido. Posicion: {Posicion}", posicion);
                return BadRequest(new { message = "Formato de posición inválido. Use: 1A-11-1111" });
            }
            try
            {
                List<BultoDTO> bultos;
                bultos = await _controlarService.ObtenerBultos(posicion);
                return Ok(bultos);
            }
            catch (Exception ex)
            {
                _logger.LogError("Error obteniendo bultos en CONTROLAR (POSIBLE BLOQUEO EN BULTO.DBF). Posicion: {Posicion}, Mensaje: {Ex}", posicion, ex.Message);
                return StatusCode(500, new { message = "Ocurrió un error inesperado." });
            }
        }
        
        [HttpGet("AddBulto")]
        public async Task<IActionResult> ObtenerNuevoBulto(string codigo)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(codigo))
                {
                    _logger.LogWarning("Se recibió un código vacío en AddBulto.");
                    return BadRequest("Debe enviar un código.");
                }
                int codigoBulto = Convert.ToInt32(codigo);
                var (bulto, error) = await _controlarService.ObtenerBultoPorCodigo(codigoBulto);

                if (error != null)
                {
                    _logger.LogWarning("Bulto {Codigo} no válido en AddBulto. Motivo: {Motivo}", codigo, error);
                    return BadRequest(new { mensaje = error });
                }

                if (bulto == null)
                {
                    _logger.LogError("Bulto {Codigo}: Servicio devolvió null sin error en AddBulto", codigo);
                    return BadRequest(new { mensaje = "No se pudo obtener el bulto." });
                }

                _logger.LogInformation("Bulto {Codigo} recuperado correctamente en AddBulto.", codigo);
                return Ok(bulto);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex,
                   "Error inesperado en AddBulto para el código {Codigo}. Posible bloqueo de BULTO.DBF.",
                   codigo);
                return StatusCode(500, new { message = "Ocurrió un error inesperado." });
            }
        }

        [HttpPost("CierreControl")]
        public async Task<IActionResult> CerrarControl([FromBody] CierreControlRequest request)
        {
            try
            {
                if (request == null || request.Bultos == null || !request.Bultos.Any())
                    return BadRequest("No se recibieron bultos.");
                _logger.LogInformation("Iniciando proceso de cierre de Control. Posicion: {Posicion}. Operador: {Operador}", request.PosicionSeleccionada, request.Operador);
                bool resultado = await _controlarService.CerrarControl(request);                
                if (!resultado)
                    return BadRequest(new { success = false, message = "Error al CerrarControl en SQL" });

                return Ok(new { success = true });
            }
            catch (Exception ex)
            {
                _logger.LogError("Error en CerrarControl por ubicacion. Posicion: {Posicion}. Operador: {Operador}. ERROR: {Ex}", request.PosicionSeleccionada, request.Operador, ex.Message);
                return StatusCode(500, new { success = false, message = "Error general", error = ex.Message });
            }
        }


    }
}
