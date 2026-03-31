using ApiAppDeposito.Context;
using ApiAppDeposito.Features.Controlar.Models;
using Azure.Core;
using Microsoft.EntityFrameworkCore;

namespace ApiAppDeposito.Features.Controlar.Services
{
    public interface IControlarService
    {
        Task<List<BultoDTO>> ObtenerBultos(string ubicacion);
        Task<(BultoDTO? bulto, string? error)> ObtenerBultoPorCodigo(int codigo);
        Task<bool> CerrarControl(CierreControlRequest request);
    }

    public class ControlarService : IControlarService
    {
        private readonly ILogger<ControlarService> _logger;
        private readonly GralContext _context;

        public ControlarService(ILogger<ControlarService> logger, GralContext rsfContext)
        {
            _logger = logger;
            _context = rsfContext;
        }

        //BUSQUEDA POR POSICION, OBTENCION DE BULTOS
        public async Task<List<BultoDTO>> ObtenerBultos(string ubicacion)
        {
            var bultos = await _context.Bultos
                    .Where(x => x.Posicion == ubicacion && x.Fecha_Sal == null)
                    .OrderBy(x => x.Posicion)
                    .Select(x => new BultoDTO
                    {
                        Codigo = x.Codigo,
                        Articulo = x.Articulo,
                        Marca = x.Marca,
                        Fabrica = x.Fabrica,
                        Posicion = x.Posicion,
                        Cantidad = x.Cantidad,
                        Fecha_Salida = x.Fecha_Sal,
                        Hora_Salida = x.Hora_Sal,
                        Perdido = x.Perdido,
                        Perdido_Fecha = x.Perdido_Fe,
                        Control = x.Control,
                        Control_Fecha = x.Control_Fe
                    })
                    .ToListAsync();

            return bultos;
        }


        //BUSQUEDA DE BULTO POR CODIGO DE BULTO
        public async Task<(BultoDTO? bulto, string? error)> ObtenerBultoPorCodigo(int codigo)
        {
            var entidad = await _context.Bultos
                .FirstOrDefaultAsync(x => x.Codigo == codigo);

            if (entidad == null)
                return (null, $"El bulto {codigo} no existe.");

            if (entidad.Fecha_Sal != null)
                return (null, $"El bulto {codigo} ya fue dado de baja.");

            var dto = new BultoDTO
            {
                Codigo = entidad.Codigo,
                Articulo = entidad.Articulo,
                Marca = entidad.Marca,
                Fabrica = entidad.Fabrica,
                Posicion = entidad.Posicion,
                Cantidad = entidad.Cantidad,
                Perdido = entidad.Perdido
            };

            return (dto, null);
        }


        //CIERRE DE CONTROL
        public async Task<bool> CerrarControl(CierreControlRequest request)
        {
            try
            {
                DateTime fecha = DateTime.Now.Date;
                var controlados = request.Bultos
                    .Where(b => b.EsSeleccionado && !b.EsAgregado && !b.EsFaltante)
                    .ToList();

                var agregados = request.Bultos
                    .Where(b => b.EsAgregado)
                    .ToList();

                var faltantes = request.Bultos
                    .Where(b => b.EsFaltante)
                    .ToList();

                using var transaction = await _context.Database.BeginTransactionAsync();

                await ActualizarControlados(controlados, fecha, request.Operador);
                await ActualizarAgregados(agregados, fecha, request.Operador, request.PosicionSeleccionada);
                await ActualizarFaltantes(faltantes, fecha, request.Operador);

                await _context.SaveChangesAsync();
                await transaction.CommitAsync();

                return true;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex,
                    "Error general en Service CerrarControl. Posicion: {Posicion}. Operador: {Operador}. ERROR: {Ex}",
                    request.PosicionSeleccionada, request.Operador, ex.Message);

                return false;
            }
        }

        //CONTROLADOS EN POSICION TRABAJADA
        private async Task ActualizarControlados(List<BultoControlar> lista, DateTime fecha, int operador)
        {
            if (!lista.Any())
                return;

            var codigos = lista.Select(x => x.Bultos.Codigo).ToList();

            var bultos = await _context.Bultos
                .Where(b => codigos.Contains(b.Codigo))
                .ToListAsync();

            foreach (var b in bultos)
            {
                b.Control = true;
                b.Control_Fe = fecha;
                b.Operador_Movimientos = operador;
                b.Perdido = false;
                _logger.LogInformation(
                                        "Bulto Controlado : {CodigoBulto} en Posicion: {Posicion} | Operador: {Operador}",
                                        b.Codigo, b.Posicion, b.Operador_Movimientos );
            }

            _logger.LogInformation("Actualizados {Cantidad} bultos como controlados.", bultos.Count);
        }

        //REUBICADOS EN POSICION TRABAJADA
        private async Task ActualizarAgregados(List<BultoControlar> lista, DateTime fecha, int operador, string posicionNueva)
        {
            if (!lista.Any())
                return;

            var codigos = lista.Select(x => x.Bultos.Codigo).ToList();

            var bultos = await _context.Bultos
                .Where(b => codigos.Contains(b.Codigo))
                .ToListAsync();

            foreach (var b in bultos)
            {
                b.Control = true;
                b.Control_Fe = fecha;
                b.Operador_Movimientos = operador;
                b.Posicion = posicionNueva;
                b.Perdido = false;
                _logger.LogInformation(
                                        "Bulto (AGREGADOS) Controlado : {CodigoBulto} en Posicion: {Posicion} | Operador: {Operador}",
                                        b.Codigo, b.Posicion, b.Operador_Movimientos);
            }

            _logger.LogInformation("Actualizados {Cantidad} bultos como agregados.", bultos.Count);
        }

        //PERDIDOS TRUE, EN POSICION TRABAJADA
        private async Task ActualizarFaltantes(List<BultoControlar> lista, DateTime fecha, int operador)
        {
            if (!lista.Any())
                return;

            var codigos = lista.Select(x => x.Bultos.Codigo).ToList();

            var bultos = await _context.Bultos
                .Where(b => codigos.Contains(b.Codigo))
                .ToListAsync();

            foreach (var b in bultos)
            {
                b.Perdido = true;
                b.Perdido_Fe = fecha;
                b.Control = true;
                b.Control_Fe = fecha;
                b.Operador_Movimientos = operador;
                _logger.LogInformation(
                                        "Bultos (FALTANTES) Controlado : {CodigoBulto} en Posicion: {Posicion} | Operador: {Operador}",
                                        b.Codigo, b.Posicion, b.Operador_Movimientos);
            }

            _logger.LogInformation("Actualizados {Cantidad} bultos como faltantes/perdidos.", bultos.Count);
        }




    }
}
