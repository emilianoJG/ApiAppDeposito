using ApiAppDeposito.Context;
using ApiAppDeposito.Features.Login.Services;
using Microsoft.AspNetCore.Mvc;

namespace ApiAppDeposito.Features.Login.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class LoginController : ControllerBase
    {
        private readonly ILogger<LoginController> _logger;
        private readonly ILoginService _loginService;
        public LoginController(ILogger<LoginController> logger, ILoginService loginService)
        {
            _logger = logger;
            _loginService = loginService;
        }

        [HttpGet]
        public async Task<IActionResult> Login(int numero)
        {
            var operador = await _loginService.Login(numero);

            if (operador == null)
                return NotFound("EL USUARIO NO EXISTE.");

            return Ok(operador);
        }

    }
}
