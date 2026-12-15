using Microsoft.EntityFrameworkCore;
using SistemaTienda.API.Exceptions;
using SistemaTienda.BLL.Servicios.Contrato;
using SistemaTienda.DAL.DBContext;
using SistemaTienda.DAL.Repositorios.Contrato;
using SistemaTienda.DTO;
using SistemaTienda.Model;
using SistemaTienda.Utility;
using System;
using System.Linq;
using System.Threading.Tasks;

namespace SistemaTienda.BLL.Servicios
{
    public class DevolucionCompraService : IDevolucionCompraService
    {
        private readonly TiendaDbContext _tiendaDbContext;
        private readonly IGenericRepository<TbComDevolucionCompra> _devolucionRepository;
        private readonly IGenericRepository<TbComDetalleDevolucionCompra> _detalleDevolucionRepository;
        private readonly IMapeoDevolucionCompra _mapeo;

        public DevolucionCompraService(TiendaDbContext tiendaDbContext,
            IGenericRepository<TbComDevolucionCompra> devolucionRepository,
            IGenericRepository<TbComDetalleDevolucionCompra> detalleDevolucionRepository,
            IMapeoDevolucionCompra mapeo)
        {
            _tiendaDbContext = tiendaDbContext;
            _devolucionRepository = devolucionRepository;
            _detalleDevolucionRepository = detalleDevolucionRepository;
            _mapeo = mapeo;
        }

        public async Task<int> CrearDevolucionCompra(DevolucionCompraCreacionDTO dto)
        {
            if (dto == null || dto.IdProveedor <= 0 || dto.IdTipoDevolucion <= 0 || dto.DetalleDevolucionCompraCreacionDTO == null || !dto.DetalleDevolucionCompraCreacionDTO.Any())
                throw new BadRequestException("Los datos de la devolución son inválidos");

            if (dto.DetalleDevolucionCompraCreacionDTO.Any(d => d.IdArticulo <= 0 || d.Cantidad <= 0 || d.Valor < 0))
                throw new BadRequestException("Cada detalle debe tener un artículo válido, una cantidad mayor que cero y un valor no negativo");

            if (dto.DetalleDevolucionCompraCreacionDTO
                .SelectMany(d => d.ImpuestosDetalleDTO ?? Enumerable.Empty<DetalleDevolucionCompraImpuestoDTO>())
                .Any(i => i.IdImpuesto <= 0 || i.IdTipoCalculo <= 0 || i.Valor < 0))
                throw new BadRequestException("Cada impuesto debe tener un identificador, tipo de cálculo y valor válidos");

            if (dto.DetalleDevolucionCompraCreacionDTO.GroupBy(d => d.IdArticulo).Any(g => g.Count() > 1))
                throw new BadRequestException("No se puede repetir el mismo artículo en los detalles de la devolución");

            var proveedor = await _tiendaDbContext.TbComProveedores
                .FirstOrDefaultAsync(p => p.Id == dto.IdProveedor && p.Estado);
            if (proveedor == null)
                throw new NotFoundException("No existe el proveedor indicado o está inactivo");

            var idsArticulos = dto.DetalleDevolucionCompraCreacionDTO
                .Select(d => d.IdArticulo)
                .ToList();
            var articulos = await _tiendaDbContext.TbComArticulos
                .Where(a => idsArticulos.Contains(a.Id))
                .ToDictionaryAsync(a => a.Id);

            var articuloInvalido = idsArticulos.FirstOrDefault(id => !articulos.ContainsKey(id) || !articulos[id].Estado);
            if (articuloInvalido > 0)
                throw new NotFoundException($"No existe el artículo indicado o está inactivo: {articuloInvalido}");

            var tipoDevolucion = await _tiendaDbContext.TbComTipoDevolucionCompras
                .FirstOrDefaultAsync(t => t.Id == dto.IdTipoDevolucion && t.Estado);
            if (tipoDevolucion == null)
                throw new BadRequestException("El tipo de devolución no existe o está inactivo");

            await using var transaction = await _tiendaDbContext.Database.BeginTransactionAsync(System.Data.IsolationLevel.Serializable);
            try
            {
                var tbDevolucion = await CrearEntidadDevolucionAsync(dto);
                await PersistirImpuestosAsync(tbDevolucion, dto);

                if (tipoDevolucion.Nombre.Equals("CREDITO", StringComparison.OrdinalIgnoreCase))
                    await GenerarCreditoProveedorAsync(tbDevolucion);

                // Crear movimiento y registros en TbInvDevolucionLote (reduce stock)
                await CrearMovimientoYDevolucionLotesAsync(tbDevolucion);

                await transaction.CommitAsync();
                return tbDevolucion.Id;
            }
            catch
            {
                await transaction.RollbackAsync();
                throw;
            }
        }

        public async Task ReversarDevolucionCompra(int id)
        {
            if (id <= 0)
                throw new BadRequestException("La devolución indicada no es válida");

            await using var transaction = await _tiendaDbContext.Database.BeginTransactionAsync(System.Data.IsolationLevel.Serializable);
            try
            {
                var devolucion = await _tiendaDbContext.TbComDevolucionCompras
                    .Include(d => d.IdTipoDevolucionNavigation)
                    .Include(d => d.TbComDetalleDevolucionCompras)
                    .Include(d => d.TbComCreditoProveedor)
                    .ThenInclude(c => c!.TbComCreditoProveedorMovimientos)
                            .ThenInclude(m => m.IdTipoMovimientoNavigation)
                    .FirstOrDefaultAsync(d => d.Id == id);

                if (devolucion == null)
                    throw new NotFoundException("No existe la devolución indicada");

                if (devolucion.FechaReversion.HasValue)
                    throw new ConflictException("La devolución ya fue reversada");

                if (devolucion.IdTipoDevolucionNavigation.Nombre.Equals("CREDITO", StringComparison.OrdinalIgnoreCase))
                {
                    var credito = devolucion.TbComCreditoProveedor;
                    if (credito == null)
                        throw new NotFoundException("No existe el crédito generado para la devolución");

                    var usoActivo = credito.TbComCreditoProveedorMovimientos.Any(m =>
                        m.Estado && m.IdTipoMovimientoNavigation.Nombre.Equals("USO", StringComparison.OrdinalIgnoreCase));
                    if (usoActivo)
                        throw new ConflictException("No se puede reversar la devolución porque el crédito generado ya fue aplicado a una o varias compras.");

                    credito.Estado = false;
                    credito.ValorDisponible = 0;
                }

                await RestaurarStockDevolucionAsync(devolucion);

                devolucion.Estado = 0;
                devolucion.FechaReversion = DateTime.Now;
                await _tiendaDbContext.SaveChangesAsync();
                await transaction.CommitAsync();
            }
            catch
            {
                await transaction.RollbackAsync();
                throw;
            }
        }

        private async Task RestaurarStockDevolucionAsync(TbComDevolucionCompra devolucion)
        {
            var idsDetalle = devolucion.TbComDetalleDevolucionCompras
                .Select(d => d.Id)
                .ToList();

            var devolucionesLote = await _tiendaDbContext.TbInvDevolucionLotes
                .Include(d => d.IdLoteNavigation)
                .Where(d => idsDetalle.Contains(d.IdDetalleDevolucionCompra))
                .ToListAsync();

            if (!devolucionesLote.Any())
                throw new NotFoundException("No existen lotes registrados para la devolución");

            if (devolucionesLote.Any(d => !d.Estado))
                throw new ConflictException("La devolución ya tiene lotes reversados");

            var transaccionReversion = await _tiendaDbContext.TbInvTransacciones
                .FirstOrDefaultAsync(t => t.Estado &&
                    (t.Nombre.ToLower() == "reversion devolucion compra" ||
                     t.Nombre.ToLower() == "reversar devolucion compra"));
            if (transaccionReversion == null)
                throw new NotFoundException("No existe la transacción de reversión de devolución de compra");

            foreach (var grupo in devolucionesLote.GroupBy(d => d.IdMovimiento))
            {
                _tiendaDbContext.TbInvMovimientos.Add(new TbInvMovimiento
                {
                    IdMovimientoOrigen = grupo.Key,
                    IdTransaccionInventario = transaccionReversion.Id,
                    Referencia = $"REV-DEVOLUCION-{devolucion.Id}",
                    Fecha = DateTime.Now
                });

                foreach (var devolucionLote in grupo)
                {
                    if (devolucionLote.IdLoteNavigation == null)
                        throw new NotFoundException($"No existe el lote {devolucionLote.IdLote} asociado a la devolución");

                    devolucionLote.IdLoteNavigation.StockDisponible += devolucionLote.Cantidad;
                    devolucionLote.Estado = false;
                }
            }

            await _tiendaDbContext.SaveChangesAsync();
        }

        private async Task<TbComDevolucionCompra> CrearEntidadDevolucionAsync(DevolucionCompraCreacionDTO dto)
        {
            var tbDevolucion = _mapeo.MapeoDevolucionCompraCreacionDtoATb(dto);
            tbDevolucion.FechaCreacion = DateTime.Now;
            _tiendaDbContext.TbComDevolucionCompras.Add(tbDevolucion);
            await _tiendaDbContext.SaveChangesAsync();
            return tbDevolucion;
        }

        private async Task PersistirImpuestosAsync(
            TbComDevolucionCompra devolucion,
            DevolucionCompraCreacionDTO dto)
        {
            var detallesDto = dto.DetalleDevolucionCompraCreacionDTO.ToList();
            var detallesEntidad = devolucion.TbComDetalleDevolucionCompras.ToList();

            if (detallesDto.Count != detallesEntidad.Count)
                throw new ConflictException("No se pudieron asociar los impuestos con los detalles de la devolución");

            for (var i = 0; i < detallesDto.Count; i++)
            {
                foreach (var impuesto in detallesDto[i].ImpuestosDetalleDTO ?? Enumerable.Empty<DetalleDevolucionCompraImpuestoDTO>())
                {
                    await _tiendaDbContext.Database.ExecuteSqlInterpolatedAsync($"""
                        INSERT INTO TbComImpuestoDetalleDevolucionCompra
                            (IdDetalleDevolucionCompra, IdImpuesto, Nombre, IdTipoCalculo, Valor, Estado)
                        VALUES
                            ({detallesEntidad[i].Id}, {impuesto.IdImpuesto}, {impuesto.Nombre},
                             {impuesto.IdTipoCalculo}, {impuesto.Valor}, {impuesto.Estado})
                        """);
                }
            }
        }

        private async Task<decimal> CalcularValorCreditoAsync(TbComDevolucionCompra devolucion)
        {
            var idsDetalle = devolucion.TbComDetalleDevolucionCompras
                .Select(d => d.Id)
                .ToList();

            var impuestos = await _tiendaDbContext.TbComImpuestoDetalleDevolucionCompras
                .AsNoTracking()
                .Include(i => i.IdTipoCalculoNavigation)
                .Where(i => idsDetalle.Contains(i.IdDetalleDevolucionCompra))
                .ToListAsync();

            var impuestosPorDetalle = impuestos
                .GroupBy(i => i.IdDetalleDevolucionCompra)
                .ToDictionary(g => g.Key, g => g.ToList());
            decimal total = 0m;

            foreach (var detalleDevolucion in devolucion.TbComDetalleDevolucionCompras)
            {
                var valor = detalleDevolucion.Cantidad * detalleDevolucion.Valor;
                var valorUnidad = valor;

                if (impuestosPorDetalle.TryGetValue(detalleDevolucion.Id, out var impuestosDetalle))
                {
                    foreach (var impuesto in impuestosDetalle)
                    {
                        if (impuesto.IdTipoCalculoNavigation.TipoCalculo.Equals("UNIDAD", StringComparison.OrdinalIgnoreCase))
                        {
                            valor += detalleDevolucion.Cantidad * impuesto.Valor;
                        }
                        else if (impuesto.IdTipoCalculoNavigation.TipoCalculo.Equals("PORCENTAJE", StringComparison.OrdinalIgnoreCase))
                        {
                            valor += valorUnidad * impuesto.Valor;
                        }
                        else
                        {
                            throw new BadRequestException($"El tipo de cálculo de impuesto '{impuesto.IdTipoCalculoNavigation.TipoCalculo}' no es válido");
                        }
                    }
                }

                total += valor;
            }
            return decimal.Round(total, 4, MidpointRounding.AwayFromZero);
        }

        private async Task GenerarCreditoProveedorAsync(TbComDevolucionCompra devolucion)
        {
            var creditoExistente = await _tiendaDbContext.TbComCreditoProveedors
                .AnyAsync(c => c.IdDevolucionCompra == devolucion.Id);
            if (creditoExistente)
                throw new ConflictException("La devolución ya tiene un crédito generado");

            var valor = await CalcularValorCreditoAsync(devolucion);
            if (valor <= 0)
                throw new BadRequestException("El valor del crédito debe ser mayor que cero");

            var credito = new TbComCreditoProveedor
            {
                IdDevolucionCompra = devolucion.Id,
                ValorOriginal = valor,
                ValorDisponible = valor,
                FechaCreacion = DateTime.Now,
                Estado = true
            };
            _tiendaDbContext.TbComCreditoProveedors.Add(credito);
            await _tiendaDbContext.SaveChangesAsync();
        }

        private async Task CrearMovimientoYDevolucionLotesAsync(TbComDevolucionCompra devolucion)
        {
            var trans = await _tiendaDbContext.TbInvTransacciones
                .FirstOrDefaultAsync(t => t.Nombre.ToLower() == "devolucion compra");
            if (trans == null)
                throw new NotFoundException("No existe la transacción 'Devolucion Compra' en TbInvTransacciones");

            var referenciasCompras = await _tiendaDbContext.TbCompras
                .Where(c => c.IdProveedor == devolucion.IdProveedor
                    && c.IdEstadoCompraNavigation.Nombre.ToLower() != "reversada")
                .Select(c => c.Documento + "ID" + c.Id)
                .ToListAsync();

            if (!referenciasCompras.Any())
                throw new ConflictException("El proveedor no tiene compras vigentes para los artículos de la devolución");

            var movimiento = new TbInvMovimiento
            {
                IdTransaccionInventario = trans.Id,
                Referencia = devolucion.Id.ToString(),
                Fecha = DateTime.Now
            };
            _tiendaDbContext.TbInvMovimientos.Add(movimiento);
            await _tiendaDbContext.SaveChangesAsync();

            // Por cada detalle de la devolucion, crear TbInvDevolucionLote y reducir stock del lote
            foreach (var detalleDevolucion in devolucion.TbComDetalleDevolucionCompras)
            {
                var lotes = await _tiendaDbContext.TbInvLotes
                    .Include(l => l.IdMovimientoNavigation)
                    .Where(l => l.IdDetalleCompraNavigation.IdArticuloNavigation.Id == detalleDevolucion.IdArticulo
                        && l.Estado
                        && l.StockDisponible > 0
                        && !l.IdMovimientoNavigation.IdMovimientoOrigen.HasValue
                        && l.IdMovimientoNavigation.Referencia != null
                        && referenciasCompras.Contains(l.IdMovimientoNavigation.Referencia))
                    .OrderBy(l => l.FechaExpiracion.HasValue ? 0 : 1)
                    .ThenBy(l => l.FechaExpiracion)
                    .ThenBy(l => l.FechaIngreso)
                    .ToListAsync();

                if (!lotes.Any())
                    throw new ConflictException($"No existe stock elegible del artículo {detalleDevolucion.IdArticulo} para el proveedor indicado");

                var idsMovimientos = lotes.Select(l => l.IdMovimiento).Distinct().ToList();
                var movimientosReversados = await _tiendaDbContext.TbInvMovimientos
                    .Where(m => m.IdMovimientoOrigen.HasValue
                        && idsMovimientos.Contains(m.IdMovimientoOrigen.Value))
                    .Select(m => m.IdMovimientoOrigen!.Value)
                    .Distinct()
                    .ToListAsync();

                var cantidadRestante = (decimal)detalleDevolucion.Cantidad;
                foreach (var lote in lotes.Where(l => !movimientosReversados.Contains(l.IdMovimiento)))
                {
                    if (cantidadRestante <= 0)
                        break;

                    var cantidad = Math.Min(cantidadRestante, lote.StockDisponible);
                    _tiendaDbContext.TbInvDevolucionLotes.Add(new TbInvDevolucionLote
                    {
                        IdMovimiento = movimiento.Id,
                        IdDetalleDevolucionCompra = detalleDevolucion.Id,
                        IdLote = lote.Id,
                        Cantidad = cantidad,
                        CostoUnitario = lote.CostoUnitario,
                        Estado = true
                    });

                    lote.StockDisponible -= cantidad;
                    cantidadRestante -= cantidad;
                }

                if (cantidadRestante > 0)
                    throw new ConflictException($"La cantidad a devolver del artículo {detalleDevolucion.IdArticulo} excede el stock disponible elegible");
            }
            
            await _tiendaDbContext.SaveChangesAsync();
        }

        public async Task<List<TipoDevolucionDTO>> ListaTiposDevolucion()
        {
            var TiposDevoluciones = await _tiendaDbContext.TbComTipoDevolucionCompras.Where(t => t.Estado == true && t.EstadoVisual == true).ToListAsync();
            return TiposDevoluciones.Select(t => new TipoDevolucionDTO
            {
                Id = t.Id,
                Nombre = t.Nombre
            }).ToList();
        }

        public async Task<List<DevolucionCompraDTO>> ListarDevolucionesFechas(DateOnly fechaInicio, DateOnly fechaFin)
        {
            if (fechaInicio > fechaFin)
                throw new BadRequestException("La fecha inicial no puede ser mayor que la fecha final");

            var inicio = fechaInicio.ToDateTime(TimeOnly.MinValue);
            var fin = fechaFin.ToDateTime(TimeOnly.MaxValue);

            var devoluciones = await _tiendaDbContext.TbComDevolucionCompras
                .AsNoTracking()
                .Where(d => d.FechaCreacion >= inicio && d.FechaCreacion <= fin)
                .Include(d => d.IdTipoDevolucionNavigation)
                .Include(d => d.IdProveedorNavigation)
                    .ThenInclude(p => p.IdPersonaNavigation)
                .Include(d => d.TbComDetalleDevolucionCompras)
                    .ThenInclude(detalle => detalle.IdArticuloNavigation)
                .OrderByDescending(d => d.FechaCreacion)
                .ToListAsync();

            await CargarImpuestosAsync(devoluciones.SelectMany(d => d.TbComDetalleDevolucionCompras));
            return _mapeo.MapeoListaDevolucionesCompraTbADto(devoluciones);
        }

        public async Task<CreditoProveedorDTO> ObtenerCreditoPorDevolucion(int idDevolucion)
        {
            if (idDevolucion <= 0)
                throw new BadRequestException("La devolución indicada no es válida");

            var devolucion = await _tiendaDbContext.TbComDevolucionCompras
                .AsNoTracking()
                .Include(d => d.IdProveedorNavigation)
                .Include(d => d.TbComCreditoProveedor)
                    .ThenInclude(c => c!.TbComCreditoProveedorMovimientos)
                        .ThenInclude(m => m.IdTipoMovimientoNavigation)
                .FirstOrDefaultAsync(d => d.Id == idDevolucion);

            if (devolucion == null)
                throw new NotFoundException("No existe la devolución indicada");

            var credito = devolucion.TbComCreditoProveedor;
            if (credito == null)
                throw new NotFoundException("No existe un crédito asociado a la devolución indicada");

            return new CreditoProveedorDTO
            {
                Id = credito.Id,
                IdDevolucionCompra = credito.IdDevolucionCompra,
                IdProveedor = devolucion.IdProveedor,
                Proveedor = devolucion.IdProveedorNavigation.RazonSocial,
                ValorOriginal = credito.ValorOriginal,
                ValorDisponible = credito.ValorDisponible,
                FechaCreacion = credito.FechaCreacion,
                Detalles = [],
                Estado = credito.Estado,
                Movimientos = credito.TbComCreditoProveedorMovimientos
                    .Select(m => new CreditoProveedorMovimientoDTO
                    {
                        Id = m.Id,
                        IdCreditoProveedor = m.IdCreditoProveedor,
                        IdCompra = m.IdCompra,
                        IdTipoMovimiento = m.IdTipoMovimiento,
                        TipoMovimiento = m.IdTipoMovimientoNavigation.Nombre,
                        Valor = m.Valor,
                        FechaCreacion = m.FechaCreacion,
                        Observacion = m.Observacion,
                        Estado = m.Estado
                    })
                    .ToList()
            };
        }

        public async Task<List<DetalleDevolucionCompraDTO>> ListarDetallesDevolucion(int idDevolucionCompra)
        {
            if (idDevolucionCompra <= 0)
                throw new BadRequestException("La devolución indicada no es válida");

            var detalles = await _tiendaDbContext.TbComDetalleDevolucionCompras
                .AsNoTracking()
                .Where(d => d.IdDevolucionCompra == idDevolucionCompra)
                .Include(d => d.IdArticuloNavigation)
                .ToListAsync();

            if (!detalles.Any())
                 throw new NotFoundException("No se encontraron detalles para la devolución indicada");

            await CargarImpuestosAsync(detalles);
            return _mapeo.MapeoListaDetallesDevolucionTbADto(detalles);
        }

        private async Task CargarImpuestosAsync(IEnumerable<TbComDetalleDevolucionCompra> detalles)
        {
            var listaDetalles = detalles.ToList();
            var idsDetalle = listaDetalles.Select(d => d.Id).ToList();
            if (!idsDetalle.Any())
                return;

            var impuestos = await _tiendaDbContext.TbComImpuestoDetalleDevolucionCompras
                .AsNoTracking()
                .Include(i => i.IdTipoCalculoNavigation)
                .Where(i => idsDetalle.Contains(i.IdDetalleDevolucionCompra))
                .ToListAsync();

            foreach (var detalle in listaDetalles)
            {
                detalle.TbComImpuestoDetalleDevolucionCompras = impuestos
                    .Where(i => i.IdDetalleDevolucionCompra == detalle.Id)
                    .ToList();
            }
        }

        public async Task<DevolucionCompraDTO> DevolucionCompra(int idDevolucion)
        {
            if (idDevolucion <= 0)
                throw new BadRequestException("La devolución indicada no es válida");

            var devolucion = await _tiendaDbContext.TbComDevolucionCompras
                .AsNoTracking()
                .Include(d => d.IdTipoDevolucionNavigation)
                .Include(d => d.IdProveedorNavigation)
                    .ThenInclude(p => p.IdPersonaNavigation)
                .Include(d => d.TbComDetalleDevolucionCompras)
                    .ThenInclude(detalle => detalle.IdArticuloNavigation)
                .Include(d => d.TbComDetalleDevolucionCompras)
                    .ThenInclude(detalle => detalle.TbComImpuestoDetalleDevolucionCompras)
                        .ThenInclude(impuesto => impuesto.IdTipoCalculoNavigation)
                .FirstOrDefaultAsync(d => d.Id == idDevolucion);
            if (devolucion == null)
                throw new NotFoundException("No se encontró la devolución indicada");

            return _mapeo.MapeoDevolucionCompraTbADto(devolucion);
        }
    }
}
