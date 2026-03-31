using ApiAppDeposito.Features.Actualizacion.Services;
using Azure.Core;
using Microsoft.AspNetCore.Mvc;

namespace ApiAppDeposito.Features.Actualizacion.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ActualizacionController : ControllerBase
    {
        private readonly ILogger<ActualizacionController> _logger;
        private readonly IActualizacionService _actualizacionService;
        public ActualizacionController(ILogger<ActualizacionController> logger, IActualizacionService actualizacionService)
        {
            _logger = logger;
            _actualizacionService = actualizacionService;
        }


        //Actualizacion de App
        [HttpGet("UpdateApp")]
        public IActionResult VerificarActualizacion(string version)
        {
            try
            {
                var resultado = _actualizacionService.VerificarActualizacion(version);
                return Ok(resultado);
            }
            catch (FileNotFoundException ex)
            {
                _logger.LogError(ex, "Archivo APK no encontrado");
                return StatusCode(500, ex.Message);
            }
            catch (InvalidDataException ex)
            {
                _logger.LogError(ex, "APK inválido");
                return StatusCode(500, ex.Message);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al verificar actualización");
                return StatusCode(500, $"Error inesperado: {ex.Message}");
            }
        }

    }
}
