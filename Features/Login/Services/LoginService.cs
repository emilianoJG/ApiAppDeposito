using ApiAppDeposito.Context;
using ApiAppDeposito.Features.Login.Models;
using Microsoft.EntityFrameworkCore;

namespace ApiAppDeposito.Features.Login.Services
{
    public interface ILoginService
    {
        Task<Usuario?> Login(int numero);
    }

    public class LoginService : ILoginService
    {

        private readonly ILogger<LoginService> _logger;
        private readonly DepositoContext _rsfContext;

        public LoginService(ILogger<LoginService> logger, DepositoContext rsfContext)
        {
            _logger = logger;
            _rsfContext = rsfContext;
        }

        public async Task<Usuario?> Login(int numero)
        {
            var operador = await _rsfContext.UsuariosDeposito
                .FirstOrDefaultAsync(c => c.Numero == numero);
            if (operador == null)
            {
                _logger.LogWarning("Operador {Numero} no encontrado en SQL UserRemitos", numero);
                return null;
            }
            return operador;
        }

    }
}
