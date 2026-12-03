using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using SistemaTienda.BLL.Servicios.Contrato;
using SistemaTienda.DAL.DBContext;
using SistemaTienda.DAL.Repositorios.Contrato;
using SistemaTienda.DTO;
using SistemaTienda.Model;
using SistemaTienda.Utility;

namespace SistemaTienda.BLL.Servicios
{
    public class InventarioService : IInventarioService
    {
        private const int TransaccionCompra = 1;
        private const int TransaccionVenta = 2;
        private const int TransaccionReversionCompra = 3;
        private const int TransaccionReversionVenta = 4;
        private const int TransaccionAjusteEntrada = 8;
        private const int TransaccionAjusteSalida = 9;
        private const int TransaccionMerma = 10;

        private readonly IGenericRepository<TbInvMovimiento> _inventarioRepo;
        private readonly IMapeos mapeo;
        private readonly IGenericRepository<TbInvTransacciones> _transacRepository;
        private readonly IGenericRepository<TbInvLote> _loteRepository;
        private readonly IGenericRepository<TbInvConsumoLote> _consumoRepository;
        private readonly ILogger<InventarioService> _logger;
        private readonly TiendaDbContext _tiendaDb;

        public InventarioService(IGenericRepository<TbInvTransacciones> transacRepository,
            IGenericRepository<TbInvMovimiento> _inventarioRepo, IMapeos mapeo, ILogger<InventarioService> logger, TiendaDbContext tiendaDb, IGenericRepository<TbInvLote> loteRepository, IGenericRepository<TbInvConsumoLote> consumoRepository)
        {
            this._transacRepository = transacRepository;
            this._inventarioRepo = _inventarioRepo;
            this.mapeo = mapeo;
            this._logger = logger;
            this._tiendaDb = tiendaDb;
            this._loteRepository = loteRepository;
            _consumoRepository = consumoRepository;
        }
        public async Task<List<InventarioLoteDTO>> ExistenciasInventario(bool incluirCeros = false)
        {
            var listaMovimientos = await this._tiendaDb.TbInvMovimientos
                .Where(tra => tra.IdTransaccionInventario == 1)
                .Include(m => m.TbInvLotes)
                    .ThenInclude(l => l.IdDetalleCompraNavigation.IdArticuloNavigation)
                        .ThenInclude(a => a.IdMarcaNavigation)
                .Include(m => m.TbInvLotes)
                    .ThenInclude(l => l.IdDetalleCompraNavigation.IdArticuloNavigation)
                        .ThenInclude(a => a.IdUnidadNavigation)
                .Include(m => m.TbInvLotes)
                    .ThenInclude(l => l.IdDetalleCompraNavigation.IdArticuloNavigation)
                        .ThenInclude(a => a.TbComArticulosImpuestos)
                        .ThenInclude(imp => imp.IdImpuestoNavigation)
                        .ToListAsync();

            // Aplanar los lotes de todos los movimientos
            var lotes = listaMovimientos.SelectMany(m => m.TbInvLotes).ToList();

            // Mapear a DTO usando el mapeador existente
            var listaDto = this.mapeo.MapeoListaDetallesLotesTbAListaDetallesLotesDto(lotes);

            // Filtrar según stock (por defecto ocultar ceros)
            var resultado = incluirCeros
                ? listaDto.Where(l => l.StockDisponible > 0).ToList()
                : listaDto.Where(l => l.StockDisponible <= 0).ToList();

            return resultado;
        }
        public async Task<List<LoteInventarioDTO>> ListaLotesInventario()
        {
            return await _tiendaDb.TbInvLotes
                .Where(l => l.Estado)
                .Select(l => new LoteInventarioDTO
                {
                    IdLote = l.Id,
                    IdArticulo = l.IdDetalleCompraNavigation.IdArticulo,
                    NumeroLote = l.NumeroLote,
                    Codigo = l.Codigo,
                    StockDisponible = l.StockDisponible
                })
                .ToListAsync();
        }

        public async Task<List<ArticuloLoteInventarioDTO>> ListaArticulosInventario(string? lote = null, string? codigo = null, int? idArticulo = null, string? nombreArticulo = null)
        {
            lote = string.IsNullOrWhiteSpace(lote) ? null : lote.Trim();
            codigo = string.IsNullOrWhiteSpace(codigo) ? null : codigo.Trim();
            nombreArticulo = string.IsNullOrWhiteSpace(nombreArticulo) ? null : nombreArticulo.Trim();

            var idsMovimientosReversados = _tiendaDb.TbInvMovimientos
                .Where(m => m.IdMovimientoOrigen.HasValue)
                .Select(m => m.IdMovimientoOrigen!.Value);

            var query = _tiendaDb.TbInvLotes
                .AsNoTracking()
                .Where(l => l.Estado)
                .Where(l => !idsMovimientosReversados.Contains(l.IdMovimiento));

            if (idArticulo.HasValue)
                query = query.Where(l => l.IdDetalleCompraNavigation.IdArticulo == idArticulo.Value);

            if (lote != null)
                query = query.Where(l => l.NumeroLote == lote);

            if (codigo != null)
                query = query.Where(l => l.Codigo == codigo);

            var datos = await query
                .Select(l => new
                {
                    IdLote = l.Id,
                    IdArticulo = l.IdDetalleCompraNavigation.IdArticulo,
                    NumeroLote = l.NumeroLote,
                    Codigo = l.Codigo,
                    StockDisponible = l.StockDisponible,
                    FechaExpiracion = l.FechaExpiracion,
                    NombreArticulo = l.IdDetalleCompraNavigation.IdArticuloNavigation.Nombre,
                    Marca = l.IdDetalleCompraNavigation.IdArticuloNavigation.IdMarcaNavigation.Nombre,
                    UnidadMedida = l.IdDetalleCompraNavigation.IdArticuloNavigation.IdUnidadNavigation.Nombre,
                    Unidad = l.IdDetalleCompraNavigation.IdArticuloNavigation.UnidadValor,
                    PrecioCompra = l.CostoUnitario,
                    Impuestos = l.IdDetalleCompraNavigation.TbComImpuestoDetalles
                        .Select(i => new DetalleImpuestoDTO
                        {
                            Id = i.Id,
                            IdDetalleCompra = i.IdDetalleCompra,
                            IdImpuesto = 0,
                            IdArticulo = l.IdDetalleCompraNavigation.IdArticulo,
                            Nombre = i.Nombre,
                            IdTipoCalculo = i.IdTipoCalculo,
                            Valor = i.Valor
                        }).ToList()
                })
                .ToListAsync();

            var resultado = datos.Select(d => new ArticuloLoteInventarioDTO
            {
                IdLote = d.IdLote,
                IdArticulo = d.IdArticulo,
                NumeroLote = d.NumeroLote.Trim(),
                Codigo = d.Codigo.Trim(),
                StockDisponible = d.StockDisponible,
                FechaExpiracion = d.FechaExpiracion,
                NombreArticulo = d.NombreArticulo,
                Marca = d.Marca.Trim(),
                UnidadMedida = d.UnidadMedida.Trim(),
                Unidad = d.Unidad,
                PrecioCompra = d.PrecioCompra,
                NombreCompuesto = $"{d.Marca} {d.NombreArticulo} {d.UnidadMedida.Trim()} {(d.Unidad?.ToString() ?? string.Empty)} {d.PrecioCompra}$",
                Impuestos = d.Impuestos
            }).ToList();

            if (nombreArticulo == null)
                return resultado;

            var termino = nombreArticulo.ToLower();
            decimal? precioFiltro = decimal.TryParse(nombreArticulo, out var precio) ? precio : null;

            return resultado
                .Where(r =>
                    r.NombreCompuesto.ToLower().Contains(termino) ||
                    r.Marca.ToLower().Contains(termino) ||
                    r.NombreArticulo.ToLower().Contains(termino) ||
                    r.UnidadMedida.ToLower().Contains(termino) ||
                    (r.Unidad.HasValue && r.Unidad.Value.ToString().Contains(nombreArticulo)) ||
                    (precioFiltro.HasValue && r.PrecioCompra == precioFiltro.Value))
                .ToList();
        }

        public async Task<List<MovimientoDTO>> ListaInventario(DateOnly FechaInicio, DateOnly FechaFinal)
        {
            var inicio = FechaInicio.ToDateTime(TimeOnly.MinValue);
            var fin = FechaFinal.ToDateTime(TimeOnly.MaxValue);
            
            var tbInventario = await this._tiendaDb.TbInvMovimientos.Where(c => c.Fecha >= inicio && c.Fecha <= fin)
                .Include(t => t.IdTransaccionInventarioNavigation)
                .ToListAsync();
            var listaIventarioDto = this.mapeo.MapeoListaMovimientosTbAListaMovimientosDto(tbInventario);
            return listaIventarioDto;
        }

        public async Task<List<InventarioLoteDTO>> ListaDetallesMovimiento(int IdMovimiento)
        {
            var idTransaccion = await _tiendaDb.TbInvMovimientos
                .AsNoTracking()
                .Where(m => m.Id == IdMovimiento)
                .Select(m => (int?)m.IdTransaccionInventario)
                .FirstOrDefaultAsync();

            return idTransaccion switch
            {
                TransaccionCompra or TransaccionReversionCompra => await ListaDetallesLotesMovimientoAsync(IdMovimiento),
                TransaccionVenta or TransaccionReversionVenta => await ListaDetallesConsumosMovimientoAsync(IdMovimiento),
                TransaccionAjusteEntrada or TransaccionAjusteSalida or TransaccionMerma => await ListaDetallesAjusteMovimientoAsync(IdMovimiento),
                _ => new List<InventarioLoteDTO>()
            };
        }

        private async Task<List<InventarioLoteDTO>> ListaDetallesLotesMovimientoAsync(int idMovimiento)
        {
            var lotes = await _tiendaDb.TbInvLotes
                .AsNoTracking()
                .Where(l => l.IdMovimiento == idMovimiento)
                .Include(l => l.IdDetalleCompraNavigation.IdArticuloNavigation)
                    .ThenInclude(a => a.IdMarcaNavigation)
                .Include(l => l.IdDetalleCompraNavigation.IdArticuloNavigation)
                    .ThenInclude(a => a.IdUnidadNavigation)
                .Include(l => l.IdDetalleCompraNavigation.IdArticuloNavigation)
                    .ThenInclude(a => a.TbComArticulosImpuestos)
                        .ThenInclude(i => i.IdImpuestoNavigation)
                .ToListAsync();

            return mapeo.MapeoListaDetallesLotesTbAListaDetallesLotesDto(lotes);
        }

        private async Task<List<InventarioLoteDTO>> ListaDetallesConsumosMovimientoAsync(int idMovimiento)
        {
            var consumos = await _tiendaDb.TbInvConsumoLotes
                .AsNoTracking()
                .Where(c => c.IdMovimiento == idMovimiento)
                .Include(c => c.IdDetalleVentaNavigation)
                    .ThenInclude(d => d.IdArticuloNavigation)
                        .ThenInclude(a => a.IdMarcaNavigation)
                .Include(c => c.IdDetalleVentaNavigation)
                    .ThenInclude(d => d.IdArticuloNavigation)
                        .ThenInclude(a => a.IdUnidadNavigation)
                .Include(c => c.IdDetalleVentaNavigation)
                    .ThenInclude(d => d.IdArticuloNavigation)
                        .ThenInclude(a => a.TbComArticulosImpuestos)
                            .ThenInclude(i => i.IdImpuestoNavigation)
                                .ThenInclude(i => i.IdTipoCalculoNavigation)
                .Include(c => c.IdLoteNavigation)
                .ToListAsync();

            return mapeo.MapeoListaDetallesConsumosTbAListaDetallesConsumosDto(consumos);
        }

        private async Task<List<InventarioLoteDTO>> ListaDetallesAjusteMovimientoAsync(int idMovimiento)
        {
            return await _tiendaDb.TbInvAjusteLotes
                .AsNoTracking()
                .Where(al => al.IdMovimiento == idMovimiento)
                .Select(al => new InventarioLoteDTO
                {
                    Id = al.IdDetalleAjusteNavigation.Id,
                    IdMovimiento = al.IdMovimiento,
                    IdArticulo = al.IdLoteNavigation.IdDetalleCompraNavigation.IdArticulo,
                    StockDisponible = al.IdDetalleAjusteNavigation.Cantidad,
                    CostoUnitario = al.IdDetalleAjusteNavigation.CostoUnitario,
                    FechaExpiracion = al.IdLoteNavigation.FechaExpiracion,
                    Codigo = al.IdLoteNavigation.Codigo,
                    FechaIngreso = al.IdLoteNavigation.FechaIngreso,
                    NumeroLote = al.IdLoteNavigation.NumeroLote,
                    StockMinimo = al.IdLoteNavigation.StockMinimo,
                    Estado = al.IdDetalleAjusteNavigation.Estado && al.Estado,
                    ArticuloDTO = new ArticuloMinDTO
                    {
                        Id = al.IdLoteNavigation.IdDetalleCompraNavigation.IdArticuloNavigation.Id,
                        Nombre = $"{al.IdLoteNavigation.IdDetalleCompraNavigation.IdArticuloNavigation.IdMarcaNavigation.Nombre} {al.IdLoteNavigation.IdDetalleCompraNavigation.IdArticuloNavigation.Nombre} {al.IdLoteNavigation.IdDetalleCompraNavigation.IdArticuloNavigation.IdUnidadNavigation.Nombre.Trim()} {al.IdLoteNavigation.IdDetalleCompraNavigation.IdArticuloNavigation.UnidadValor}",
                        Descripcion = al.IdLoteNavigation.IdDetalleCompraNavigation.IdArticuloNavigation.Descripcion,
                        Papeleria = al.IdLoteNavigation.IdDetalleCompraNavigation.IdArticuloNavigation.Papeleria,
                        ValorCompra = al.IdLoteNavigation.IdDetalleCompraNavigation.IdArticuloNavigation.ValorCompra,
                        ValorVenta = al.IdLoteNavigation.IdDetalleCompraNavigation.IdArticuloNavigation.ValorVenta,
                        ArticulosImpuestosDTO = al.IdLoteNavigation.IdDetalleCompraNavigation.IdArticuloNavigation.TbComArticulosImpuestos
                            .Select(ai => new ArticuloImpuestoDTO
                            {
                                Id = ai.Id,
                                IdArticulo = ai.IdArticulo,
                                IdImpuesto = ai.IdImpuesto,
                                Estado = ai.Estado,
                                ImpuestoDTO = new ImpuestoDTO
                                {
                                    Id = ai.IdImpuestoNavigation.Id,
                                    IdImpuesto = ai.IdImpuestoNavigation.Id,
                                    Nombre = ai.IdImpuestoNavigation.Nombre,
                                    IdTipoCalculo = ai.IdImpuestoNavigation.IdTipoCalculo,
                                    Valor = ai.IdImpuestoNavigation.Valor,
                                    Estado = ai.IdImpuestoNavigation.Estado,
                                    TipoImpuestoDTO = new TipoImpuestoDTO
                                    {
                                        Id = ai.IdImpuestoNavigation.IdTipoCalculoNavigation.Id,
                                        TipoCalculo = ai.IdImpuestoNavigation.IdTipoCalculoNavigation.TipoCalculo,
                                        Estado = ai.IdImpuestoNavigation.IdTipoCalculoNavigation.Estado,
                                        EstadoVisual = ai.IdImpuestoNavigation.IdTipoCalculoNavigation.EstadoVisual
                                    }
                                }
                            }).ToList()
                    }
                })
                .ToListAsync();
        }

        public async Task<List<TransaccionInventarioDTO>> ListaTransaccionesInventario()
        {
            var listaTranInventario = await this._transacRepository.Consultar();
            var resultado = listaTranInventario.ToList().Select(tran => new TransaccionInventarioDTO
            {
                Id = tran.Id,
                Nombre = tran.Nombre,
                Signo = tran.Signo,
                Estado = tran.Estado
            }).ToList();

            return resultado;
        }

        public async Task<List<ResumenVentasDiarioDTO>> ResumenVentasDiario(DateOnly fechaInicial, DateOnly fechaFinal)
        {
            DateTime desde = fechaInicial.ToDateTime(TimeOnly.MinValue);
            DateTime hasta = fechaFinal.ToDateTime(TimeOnly.MaxValue);

            var consumos = await this._inventarioRepo.Consultar(mov =>
                mov.Fecha >= desde &&
                mov.Fecha < hasta &&
                mov.IdTransaccionInventario == 2);

            var tbConsumos = await consumos
                .Include(con => con.IdTransaccionInventarioNavigation)
                .Include(con => con.TbInvConsumoLotes)
                    .ThenInclude(det => det.IdDetalleVentaNavigation)
                        .ThenInclude(art => art.IdArticuloNavigation)
                .Include(con => con.TbInvConsumoLotes)
                    .ThenInclude(det => det.IdLoteNavigation)
                        .ThenInclude(lote => lote.IdDetalleCompraNavigation)
                            .ThenInclude(detalle => detalle.TbComImpuestoDetalles)
                .ToListAsync();

            if (!tbConsumos.Any())
                return new List<ResumenVentasDiarioDTO>();

            return tbConsumos
                .SelectMany(mov => mov.TbInvConsumoLotes.Select(det => new
                {
                    Movimiento = mov,
                    Detalle = det
                }))
                .GroupBy(item => new
                {
                    item.Detalle.IdDetalleVentaNavigation.IdArticuloNavigation.Id,
                    item.Detalle.IdDetalleVentaNavigation.IdArticuloNavigation.Nombre
                })
                .Select(res => new ResumenVentasDiarioDTO
                {
                    Articulo = new ArticuloMinDTO
                    {
                        Id = res.Key.Id,
                        Nombre = res.Key.Nombre
                    },

                    TransaccionesDTO = new TransaccionInventarioDTO
                    {
                        Id = res.First().Movimiento.IdTransaccionInventarioNavigation.Id,
                        Nombre = res.First().Movimiento.IdTransaccionInventarioNavigation.Nombre,
                        Signo = res.First().Movimiento.IdTransaccionInventarioNavigation.Signo,
                        Estado = res.First().Movimiento.IdTransaccionInventarioNavigation.Estado
                    },

                    CantidadVendida = res.Sum(d => d.Detalle.Cantidad),

                    ValorCompra = res.Sum(d =>
                        d.Detalle.Cantidad * d.Detalle.PrecioUnitario),

                    ValorVenta = res.Sum(d =>
                        d.Detalle.Cantidad * d.Detalle.IdDetalleVentaNavigation.ValorVenta),

                    Impuestos = res
                        .SelectMany(d => d.Detalle.IdLoteNavigation.IdDetalleCompraNavigation.TbComImpuestoDetalles)
                        .GroupBy(impuesto => impuesto.Id)
                        .Select(grupo => grupo.First())
                        .Select(impuesto => new DetalleImpuestoDTO
                        {
                            Id = impuesto.Id,
                            IdDetalleCompra = impuesto.IdDetalleCompra,
                            IdArticulo = res.Key.Id,
                            Nombre = impuesto.Nombre,
                            IdTipoCalculo = impuesto.IdTipoCalculo,
                            Valor = impuesto.Valor
                        })
                        .ToList()
                })
                .OrderBy(r => r.Articulo.Nombre)
                .ToList();
        }

        /*public async Task<List<ResumenVentasDiarioDTO>> ResumenVentasDiario(DateOnly fecha)
        {
            //DateTime fechaActual = DateTime.Now.Date;
            DateTime desde = fecha.ToDateTime(TimeOnly.MinValue);  // 00:00
            DateTime hasta = desde.AddDays(1);
            List<ResumenVentasDiarioDTO> resumen = new List<ResumenVentasDiarioDTO>();
            IQueryable <TbInvMovimiento> tbInventarios = await this._inventarioRepo.Consultar(inv =>
            inv.Fecha >= desde &&
            inv.Fecha< hasta);
            if(!tbInventarios.Any())
            {
                resumen = [];
                return resumen;
            }
            var listaResultado = new List<TbInvConsumoLote>();
            listaResultado = await tbInventarios.Where(inv => inv.IdTransaccionInventario == 1)
                .SelectMany(det => det.TbInvConsumoLotes).Include(det => det.IdDetalleVentaNavigation).ThenInclude(art => art.IdArticuloNavigation).ToListAsync();
            resumen = listaResultado.GroupBy(det => new
            {
                det.IdDetalleVentaNavigation.IdArticuloNavigation.Id,
                det.IdDetalleVentaNavigation.IdArticuloNavigation.Nombre
            }).Select(
                    res => new ResumenVentasDiarioDTO
                    {
                        Articulo = new ArticuloMinDTO
                        {
                            Id = res.Key.Id,
                            Nombre = res.Key.Nombre,
                        },
                        CantidadVendida = res.Sum(d => d.Cantidad),
                        ValorCompra = res.Sum(d => d.Cantidad * d.PrecioUnitario),
                        ValorVenta = res.Sum(d => d.IdDetalleVentaNavigation.Cantidad * d.IdDetalleVentaNavigation.ValorVenta),
                        UtilidadBruta = res.Sum(d => d.Cantidad * d.IdDetalleVentaNavigation.ValorVenta) - res.Sum(d => d.Cantidad * d.PrecioUnitario)
                    }
                ).ToList();
        }*/

        /*public async Task<List<ResumenVentasDiarioDTO>> ResumenVentasMensual(DateOnly fechaResumen)
        {
            DateTime fechaFin = fechaResumen.ToDateTime(TimeOnly.MinValue);  // 00:00
            DateTime fechaInicio = new DateTime(fechaFin.Year, fechaFin.Month, 1);
            List<ResumenVentasDiarioDTO> resumen = new List<ResumenVentasDiarioDTO>();
            IQueryable<TbInvInventario> tbInventarios = await this._inventarioRepo.Consultar(inv =>
            inv.FechaCreacion >= fechaInicio &&
            inv.FechaCreacion <= fechaFin);
            if (!tbInventarios.Any())
            {
                this._logger.LogInformation("No se encontraron inventarios en el rango de fechas {FechaInicio} - {FechaFin}", fechaInicio, fechaFin);
                resumen = [];
                return resumen;
            }
            var listaResultado = new List<TbDetallesInventario>();
            try
            {
                listaResultado = await tbInventarios.Where(inv => inv.IdVenta != null)
                   .SelectMany(det => det.TbDetallesInventarios).Include(art => art.IdArticuloNavigation).ThenInclude(imp => imp.IdImpuestoNavigation).ToListAsync();
                resumen = listaResultado.GroupBy(det => new
                {
                    det.IdArticulo,
                    det.IdArticuloNavigation.Nombre
                }).Select(
                        res => new ResumenVentasDiarioDTO
                        {
                            Articulo = new ArticuloMinDTO
                            {
                                Id = res.Key.IdArticulo,
                                Nombre = res.Key.Nombre,
                            },
                            CantidadVendida = res.Sum(d => d.Cantidad),
                            ValorCompra = res.Sum(d => d.Cantidad * d.PrecioCompra),
                            ValorVenta = res.Sum(d => d.Cantidad * d.PrecioVenta),
                            UtilidadBruta = res.Sum(d => d.Cantidad * d.PrecioVenta) - res.Sum(d => d.Cantidad * d.PrecioCompra)
                        }
                    ).ToList();
                return resumen;
            }
            catch
            {
                this._logger.LogError("Error al generar el resumen de ventas mensual para el rango de fechas {FechaInicio} - {FechaFin}", fechaInicio, fechaFin);
                throw;
            }
        }*/
    }
}
