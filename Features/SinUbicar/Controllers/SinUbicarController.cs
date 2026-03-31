using ApiAppDeposito.Features.SinUbicar.Models;
using ApiAppDeposito.Features.SinUbicar.Services;
using Microsoft.AspNetCore.Mvc;

namespace ApiAppDeposito.Features.SinUbicar.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class SinUbicarController : ControllerBase
    {
        private readonly ILogger<SinUbicarController> _logger;
        private readonly ISinUbicarService _sinUbicarService;

        public SinUbicarController(ILogger<SinUbicarController> logger, ISinUbicarService sinUbicarService)
        {
            _logger = logger;
            _sinUbicarService = sinUbicarService;
        }

        //Se obtienen las marcas correspondiente a la posicion que se le pasa
        [HttpGet("ObtenerMarcas")]
        public async Task<IActionResult> ObtenerMarcas([FromQuery] Filtros filtros)
        {
            try
            {
                var marcas = await _sinUbicarService.ObtenerMarcas(filtros);
                if (marcas.Count == 0)
                    return NotFound(new { message = "No existe la posición o no tiene bultos disponibles." });
                return Ok(marcas);
            }
            catch (Exception ex)
            {
                _logger.LogError("Error obteniendo Marcas en SIN UBICACION (POSIBLE BLOQUEO EN BULTO.DBF). Posicion: {Posicion}, Mensaje: {Ex}", filtros.Posicion, ex.Message);
                return StatusCode(500, new { message = "Ocurrió un error inesperado." });
            }
        }
        
        //Se obtienen las fechas de ingreso de los bultos con filtros de posicion y marca
        [HttpGet("ObtenerFechas")]
        public async Task<IActionResult> ObtenerFechas([FromQuery] Filtros filtros)
        {
            try
            {
                var fechas = await _sinUbicarService.ObtenerFechas(filtros);
                if (fechas == null || fechas.Count == 0)
                {
                    return NotFound(new { message = "No se encontraron fechas para los filtros especificados." });
                }
                return Ok(fechas);
            }
            catch (Exception ex)
            {
                _logger.LogError(
                    "Error obteniendo Fechas en SIN UBICACION (POSIBLE BLOQUEO EN BULTO.DBF). Posicion: {Posicion}, Marca: {Marca}, Mensaje: {Ex}",
                    filtros.Posicion, filtros.Marca, ex.Message);
                return StatusCode(500, new { message = "Ocurrió un error inesperado." });
            }
        }

        //se obtienen los butlos sin salida con los filtros anteriores
        [HttpGet("ObtenerBultos")]
        public async Task<IActionResult> ObtenerBultos([FromQuery] Filtros filtros)
        {
            try
            {
                var bultos = await _sinUbicarService.ObtenerBultos(filtros);
                if (bultos == null || bultos.Count == 0)                {
                    return NotFound(new { message = "No se encontraron bultos para los filtros especificados." });
                }
                return Ok(bultos);
            }
            catch (Exception ex)
            {
                _logger.LogError(
                    "Error obteniendo Bultos en SIN UBICACION. Posicion: {Posicion}, Marca: {Marca}, Fecha: {Fecha_Ingr}, Mensaje: {Ex}",
                    filtros.Posicion, filtros.Marca, string.Join(",", filtros.Fechas_Ingr ?? new()), ex.Message);
                return StatusCode(500, new { message = "Ocurrió un error inesperado." });
            }
        }

        [HttpPost("CierreSinUbicar")]
        public async Task<IActionResult> Reubicar([FromBody] CierreSinUbicarRequest request)
        {
            try
            {
                if (request == null)
                    return BadRequest("No se recibieron Datos al cerrar el proceso de Cierre sin Ubicación.");

                _logger.LogInformation("Iniciando proceso de Reubicar bulto sin Ubicación. Posicion: {Posicion}. Operador: {Operador}", request.PosicionSeleccionada, request.Operador);
                
                bool resultado = await _sinUbicarService.Reubicar(request);
                if (!resultado)
                    return BadRequest(new { success = false, message = "Error al Reubicar Bulto sin Ubicación en SQL" });              

                return Ok(new { success = true });
            }
            catch (Exception ex)
            {
                _logger.LogError("Error en Reubicar Bulto ubicación. Posicion: {Posicion}. Operador: {Operador}. ERROR: {Ex}", request.PosicionSeleccionada, request.Operador, ex.Message);
                return StatusCode(500, new { success = false, message = "Error general", error = ex.Message });
            }
        }


    }
}
