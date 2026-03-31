using ApiAppDeposito.Context;
using ApiAppDeposito.Features.Baja.Models;
using Microsoft.EntityFrameworkCore;

namespace ApiAppDeposito.Features.Baja.Services
{
    public interface IBajaService
    {
        Task<List<Deposito3DTO>?> CierreBaja(BajaRequest request);
        Task<(BultoBajaDTO? bulto, string? error)> ObtenerBulto(int codigo);
    }

    public class BajaService : IBajaService
    {
        private readonly ILogger<BajaService> _logger;
        private readonly GralContext _context;

        public BajaService(ILogger<BajaService> logger, GralContext rsfContext)
        {
            _logger = logger;
            _context = rsfContext;
        }

        //BUSQUEDA DE BULTO POR CODIGO
        public async Task<(BultoBajaDTO? bulto, string? error)> ObtenerBulto(int codigo)
        {
            var entidad = await _context.Bultos
                .FirstOrDefaultAsync(x => x.Codigo == codigo);

            if (entidad == null)
                return (null, $"El bulto {codigo} no existe.");

            if (entidad.Fecha_Sal != null)
                return (null, $"El bulto {codigo} ya fue dado de baja.");

            var dto = new BultoBajaDTO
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

        //BAJA FINALIZADA DE BULTOS
        public async Task<List<Deposito3DTO>?> CierreBaja(BajaRequest request)
        {
            try
            {
                // ADD FECHA, HORA OPERADOR EN BULTOS
                var codigos = request.Bultos
                    .Where(b => b.Codigo.HasValue)
                    .Select(b => b.Codigo!.Value)
                    .ToList();

                if (!codigos.Any())
                    return null;

                if (!TimeOnly.TryParse(request.Hora, out var hora))
                    throw new InvalidOperationException("Hora inválida.");

                var filasBultos = await _context.Bultos
                    .Where(b => codigos.Contains(b.Codigo))
                    .ExecuteUpdateAsync(setters => setters
                        .SetProperty(b => b.Fecha_Sal, request.Fecha)
                        .SetProperty(b => b.Hora_Sal, hora)
                        .SetProperty(b => b.Operador_Movimientos, request.Operador)
                    );

                _logger.LogInformation("BULTOS actualizados: {Cantidad}. Operador: {Operador}", filasBultos,
                    request.Operador
                );

                var productosADescontar = request.Bultos
                    .GroupBy(b => new { b.Marca, b.Articulo })
                    .Select(g => new
                    {
                        g.Key.Marca,
                        g.Key.Articulo,
                        Cantidad = g.Sum(x => x.Cantidad)
                    })
                    .ToList();

                foreach (var prod in productosADescontar)
                {
                    var filas = await _context.Productos
                        .Where(p => p.Marca == prod.Marca
                                 && p.Articulo == prod.Articulo)
                        .ExecuteUpdateAsync(setters => setters
                            .SetProperty(
                                p => p.Dep3,
                                p => p.Dep3 >= prod.Cantidad
                                        ? p.Dep3 - prod.Cantidad
                                        : 0
                            )
                        );
                    if (filas > 0)
                    {
                        _logger.LogInformation(
                            "PRODUCTO actualizado | Marca: {Marca} Artículo: {Articulo} Cantidad descontada: {Cantidad}",
                            prod.Marca,
                            prod.Articulo,
                            prod.Cantidad
                        );
                    }
                    else
                    {
                        _logger.LogWarning(
                            "PRODUCTO NO encontrado | Marca: {Marca} Artículo: {Articulo}",
                            prod.Marca,
                            prod.Articulo
                        );
                    }
                }
                var claves = productosADescontar
                    .Select(p => $"{p.Marca}|{p.Articulo}")
                    .ToList();

                var depositos3 = await _context.Productos
                    .Where(p => claves.Contains(p.Marca + "|" + p.Articulo))
                    .Select(p => new Deposito3DTO
                    {
                        Marca = p.Marca,
                        Articulo = p.Articulo,
                        Dep3 = p.Dep3
                    })
                    .ToListAsync();
                return depositos3;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex,
                    "Error general en Service CierreBaja. ERROR: {Ex}", ex.Message);
                return null;
            }
        }



    }
}
