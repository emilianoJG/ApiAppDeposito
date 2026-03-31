using ApiAppDeposito.Context;
using ApiAppDeposito.Features.SinUbicar.Models;
using Microsoft.EntityFrameworkCore;
using System.Linq;

namespace ApiAppDeposito.Features.SinUbicar.Services
{
    public interface ISinUbicarService
    {
        Task<List<string>> ObtenerMarcas(Filtros filtros);
        Task<List<DateTime>> ObtenerFechas(Filtros filtros);
        Task<List<BultoDTO>> ObtenerBultos(Filtros filtros);
        Task<bool> Reubicar(CierreSinUbicarRequest request);
    }

    public class SinUbicarService : ISinUbicarService
    {

        private readonly ILogger<SinUbicarService> _logger;
        private readonly GralContext _context;

        public SinUbicarService(ILogger<SinUbicarService> logger, GralContext rsfContext)
        {
            _logger = logger;
            _context = rsfContext;
        }

        public async Task<List<string>> ObtenerMarcas(Filtros filtros)
        {
            if (string.IsNullOrWhiteSpace(filtros.Posicion))
                return new List<string>();

            string posicion = new string(filtros.Posicion
                .Where(char.IsLetterOrDigit)
                .ToArray());

            var marcas = await _context.Bultos
                .AsNoTracking()
                .Where(b => b.Posicion == posicion && b.Fecha_Sal == null)
                .Select(b => b.Marca)
                .Distinct()
                .OrderBy(m => m)
                .ToListAsync();

            return marcas;
        }

        public async Task<List<DateTime>> ObtenerFechas(Filtros filtros)
        {
            if (string.IsNullOrWhiteSpace(filtros.Posicion) ||
                string.IsNullOrWhiteSpace(filtros.Marca))
                return new List<DateTime>();

            string posicion = new string(filtros.Posicion
                .Where(char.IsLetterOrDigit)
                .ToArray());

            string marca = filtros.Marca.Trim();

            var fechas = await _context.Bultos
                .AsNoTracking()
                .Where(b =>
                    b.Posicion == posicion &&
                    b.Marca == marca &&
                    b.Fecha_Sal == null &&
                    b.Fecha_Ingr != null
                )
                .Select(b => b.Fecha_Ingr!.Value)
                .Distinct()
                .OrderBy(f => f)
                .ToListAsync();

            return fechas;
        }

        public async Task<List<BultoDTO>> ObtenerBultos(Filtros filtros)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(filtros.Posicion) ||
                    string.IsNullOrWhiteSpace(filtros.Marca) ||
                    filtros.Fechas_Ingr == null || !filtros.Fechas_Ingr.Any())
                {
                    return new List<BultoDTO>();
                }

                string posicion = new string(
                    filtros.Posicion.Where(char.IsLetterOrDigit).ToArray()
                );

                string marca = filtros.Marca.Trim();

                var fechas = filtros.Fechas_Ingr
                    .Select(f => f.Date)
                    .ToList();

                var bultosDb = await _context.Bultos
                    .AsNoTracking()
                    .Where(b =>
                        b.Posicion == posicion &&
                        b.Marca == marca &&
                        b.Fecha_Sal == null &&
                        fechas.Contains(b.Fecha_Ingr.Value)
                    )
                    .OrderBy(b => b.Codigo)
                    .ToListAsync();

                var resultado = bultosDb.Select(b => new BultoDTO
                {
                    Codigo = b.Codigo,
                    Articulo = b.Articulo,
                    Marca = b.Marca,
                    Fabrica = b.Fabrica,
                    Posicion = b.Posicion,
                    Cantidad = b.Cantidad,
                    Perdido = b.Perdido,
                    Control = b.Control
                }).ToList();

                return resultado;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex,
                    "Error en ObtenerBultos. Posicion={pos}, Marca={marca}, Fechas={fechas}",
                    filtros.Posicion, filtros.Marca, string.Join(",", filtros.Fechas_Ingr ?? new()));

                throw;
            }
        }

        public async Task<bool> Reubicar(CierreSinUbicarRequest request)
        {
            try
            {
                if (request.Bulto == null || request.Bulto.Count == 0)
                    return false;

                var bultos = await _context.Bultos
                    .Where(b => request.Bulto.Contains(b.Codigo))
                    .ToListAsync();

                if (bultos.Count == 0)
                    return false;

                foreach (var b in bultos)
                {
                    b.Posicion = request.PosicionSeleccionada;
                    b.Operador_Movimientos = request.Operador;
                    _logger.LogInformation(
                                        "Bulto reubicado. Codigo: {CodigoBulto} | Nueva Posicion: {Posicion} | Operador: {Operador}",
                                        b.Codigo,
                                        request.PosicionSeleccionada,
                                        request.Operador
                                    );
                }
                await _context.SaveChangesAsync();
                return true;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex,
                    "Error general en Service Reubicar bulto Sin Ubicacion. Posicion: {Posicion}. Operador: {Operador}. ERROR: {Ex}",
                    request.PosicionSeleccionada, request.Operador, ex.Message);

                return false;
            }
        }




    }
}
