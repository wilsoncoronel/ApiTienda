using Microsoft.EntityFrameworkCore;
using System.Data;
using SistemaTienda.BLL.Servicios.Contrato;
using SistemaTienda.DAL.DBContext;
using SistemaTienda.DAL.Repositorios.Contrato;
using SistemaTienda.DTO;
using SistemaTienda.Model;
using SistemaTienda.Utility;
using SistemaTienda.API.Exceptions;

namespace SistemaTienda.BLL.Servicios
{
    public class VentaService : IVentaService
    {
        private readonly TiendaDbContext _tiendaDbContext;
        private readonly IGenericRepository<TbVenta> _ventaRepository;
        private readonly IGenericRepository<TbVenDetalleVenta> _detalleRepository;
        private readonly IMapeos _mapper;

        public VentaService(TiendaDbContext tiendaDbContext, IGenericRepository<TbVenta> ventaRepository, IGenericRepository<TbVenDetalleVenta> detalleRepository, IMapeos mapper)
        {
            this._tiendaDbContext = tiendaDbContext;
            this._ventaRepository = ventaRepository;
            this._detalleRepository = detalleRepository;
            this._mapper = mapper;
        }
        public async Task<int> RegistrarVenta(VentaCreacionDTO ventaDto)
        {
            if (ventaDto.TotalVenta < 0)
                throw new ConflictException("El total de la venta no puede ser negativo");

            var estadoVenta = await _tiendaDbContext.TbVenEstadosVentas
                .FirstOrDefaultAsync(e => e.Id == ventaDto.IdEstado);
            if (estadoVenta == null)
                throw new NotFoundException("Estado de venta no encontrado");

            var esVentaPendiente = estadoVenta.Nombre.Equals("pendiente", StringComparison.OrdinalIgnoreCase);
            if (!esVentaPendiente && ventaDto.PagoVenta == null)
                throw new ConflictException("La venta debe incluir la información del pago");

            // Transacción con aislamiento para reducir condiciones de carrera
            using var transaction = await _tiendaDbContext.Database.BeginTransactionAsync(IsolationLevel.Serializable);
            try
            {
                var codFech = DateTime.Now.ToString("ddMMyyy");

                // Crear entidad Venta y sus detalles
                var tbVenta = new TbVenta
                {
                    IdCliente = ventaDto.IdCliente,
                    FechaVenta = ventaDto.FechaCompra,
                    FechaCreacion = DateTime.Now,
                    IdEstadoVenta = ventaDto.IdEstado,
                    EstadoVisual = ventaDto.EstadoVisual,
                    IdUsuarioCreador = ventaDto.UsuarioCreadorId,
                    IdTransaccion = ventaDto.IdTransaccion
                };

                tbVenta.TbVenDetalleVenta = ventaDto.DetalleVentaCreacionDto
                    .Select(d => new TbVenDetalleVenta
                    {
                        IdArticulo = d.IdArticulo,
                        Cantidad = d.Cantidad,
                        Descripcion = d.Descripcion ?? string.Empty,
                        ValorCompra = d.ValorCompra,
                        ValorVenta = d.ValorVenta,
                    })
                    .ToList();

                // Guardar venta y detalles para obtener Ids de detalle
                _tiendaDbContext.TbVentas.Add(tbVenta);
                await _tiendaDbContext.SaveChangesAsync();
                if(tbVenta.Id != 0)
                {
                    tbVenta.Documento = $"{codFech}{tbVenta.Id}1724525801";
                    await _ventaRepository.Editar(tbVenta);
                }

                var detallesPago = esVentaPendiente
                    ? new List<DetallePagoCreacionDTO>()
                    : ventaDto.PagoVenta!.DetallesPago
                    .Where(d => d.Estado)
                    .ToList();
                if (detallesPago.Any(d => d.Valor <= 0))
                    throw new ConflictException("El valor de cada detalle de pago debe ser mayor que cero");

                var idsTiposPago = detallesPago.Select(d => d.IdTipoPago).Distinct().ToList();
                var tiposPago = await _tiendaDbContext.TbVenTipoPagos
                    .Where(t => idsTiposPago.Contains(t.Id) && t.Estado)
                    .ToDictionaryAsync(t => t.Id, t => t.Nombre);
                if (tiposPago.Count != idsTiposPago.Count)
                    throw new NotFoundException("Uno o más tipos de pago no existen o están inactivos");

                var totalPagado = esVentaPendiente ? 0m : detallesPago.Sum(d => d.Valor);
                if (totalPagado > ventaDto.TotalVenta)
                    throw new ConflictException("El total pagado no puede superar el total de la venta");

                var estadoPago = await ObtenerEstadoPagoAsync(
                    esVentaPendiente ? "pendiente" : ObtenerNombreEstadoPago(totalPagado, ventaDto.TotalVenta));
                var ahora = DateTime.Now;
                var pagoVenta = new TbVenPagoVenta
                {
                    IdVenta = tbVenta.Id,
                    TotalVenta = ventaDto.TotalVenta,
                    TotalPagado = totalPagado,
                    SaldoPendiente = ventaDto.TotalVenta - totalPagado,
                    IdEstadoPago = estadoPago.Id,
                    Nota = ventaDto.PagoVenta?.Nota ?? string.Empty,
                    FechaCreacion = ventaDto.PagoVenta == null || ventaDto.PagoVenta.FechaCreacion == default
                        ? ahora
                        : ventaDto.PagoVenta.FechaCreacion,
                    FechaPago = totalPagado == ventaDto.TotalVenta ? ahora : null,
                    TbVenDetallePagos = detallesPago.Select(d => new TbVenDetallePago
                    {
                        IdTipoPago = d.IdTipoPago,
                        Valor = d.Valor,
                        NumeroComprobante = d.NumeroComprobante,
                        FechaPago = d.FechaPago == default ? ahora : d.FechaPago,
                        Nota = d.Nota,
                        Estado = true
                    }).ToList()
                };
                _tiendaDbContext.TbVenPagoVenta.Add(pagoVenta);
                await _tiendaDbContext.SaveChangesAsync();

                // Para cada detalle, consumir lotes en orden FEFO (FechaExpiracion asc, nulos al final)
                var tbMovimiento = await CrearMovimientoInventarioAsync(ventaDto.IdTransaccion.Value, tbVenta.Documento);

                foreach (var detalle in tbVenta.TbVenDetalleVenta)
                {
                    await ConsumirLotesParaDetalleAsync(tbMovimiento, detalle);
                }

                // Guardar consumos y actualizaciones de lotes 
                await _tiendaDbContext.SaveChangesAsync();

                await transaction.CommitAsync();
                return tbVenta.Id;
            }
            catch
            {
                await transaction.RollbackAsync();
                throw;
            }
        }

        private static string ObtenerNombreEstadoPago(decimal totalPagado, decimal totalVenta)
        {
            if (totalPagado == 0) return "pendiente";
            return totalPagado >= totalVenta ? "pagado" : "parcial";
        }

        private async Task<TbVentEstadosPago> ObtenerEstadoPagoAsync(string nombre)
        {
            var estado = await _tiendaDbContext.TbVentEstadosPagos
                .FirstOrDefaultAsync(e => e.Estado && e.Nombre.ToLower() == nombre);
            if (estado == null)
                throw new NotFoundException($"No existe el estado de pago '{nombre}'");
            return estado;
        }

        private async Task<TbInvMovimiento> CrearMovimientoInventarioAsync(int idTransaccionInventario, string referencia, int? idMovimientoOrigen = null)
        {
            var movimiento = new TbInvMovimiento
            {
                IdTransaccionInventario = idTransaccionInventario,
                IdMovimientoOrigen = idMovimientoOrigen,
                Referencia = referencia,
                Fecha = DateTime.Now
            };
            _tiendaDbContext.TbInvMovimientos.Add(movimiento);
            await _tiendaDbContext.SaveChangesAsync();
            return movimiento;
        }

        private async Task RestaurarConsumosActivosAsync(IEnumerable<TbInvConsumoLote> consumos)
        {
            foreach (var consumo in consumos.Where(c => c.Estado == true))
            {
                var lote = await _tiendaDbContext.TbInvLotes
                    .FirstOrDefaultAsync(l => l.Id == consumo.IdLote);

                if (lote == null)
                    throw new NotFoundException($"Lote no encontrado para IdLote {consumo.IdLote}");

                lote.StockDisponible += consumo.Cantidad;
                consumo.Estado = false;
            }
        }

        private async Task ConsumirLotesParaDetalleAsync(TbInvMovimiento movimiento, TbVenDetalleVenta detalle)
        {
            decimal cantidadRestante = detalle.Cantidad;

            var esPerecible = await _tiendaDbContext.TbComArticulos
                .AsNoTracking()
                .Where(a => a.Id == detalle.IdArticulo)
                .Select(a => a.Perecible)
                .FirstOrDefaultAsync();

            var idsTransReversion = await _tiendaDbContext.TbInvTransacciones
                .Where(t => t.Nombre.ToLower().Contains("reversion compra"))
                .Select(t => t.Id)
                .ToListAsync();

            var consultaLotes = _tiendaDbContext.TbInvLotes
                .Where(l => l.IdDetalleCompraNavigation.IdArticulo == detalle.IdArticulo
                    && l.Estado
                    && !idsTransReversion.Contains(l.IdMovimientoNavigation.IdTransaccionInventario));

            // Perecible: FEFO (lotes con expiración primero); no perecible: FIFO por fecha de ingreso
            var lotes = esPerecible
                ? await consultaLotes
                    .OrderBy(l => l.FechaExpiracion.HasValue ? 0 : 1)
                    .ThenBy(l => l.FechaExpiracion)
                    .ThenBy(l => l.FechaIngreso)
                    .ThenBy(l => l.Id)
                    .ToListAsync()
                : await consultaLotes
                    .OrderBy(l => l.FechaIngreso)
                    .ThenBy(l => l.Id)
                    .ToListAsync();

            TbInvLote? ultimoLoteConsumido = null;

            // Consumir stock positivo primero
            foreach (var lote in lotes)
            {
                if (cantidadRestante <= 0) break;

                decimal disponible = lote.StockDisponible;
                if (disponible <= 0) continue;

                decimal consumir = Math.Min(cantidadRestante, disponible);
                ultimoLoteConsumido = lote;

                var consumo = new TbInvConsumoLote
                {
                    IdMovimiento = movimiento.Id,
                    IdDetalleVenta = detalle.Id,
                    IdLote = lote.Id,
                    Cantidad = consumir,
                    PrecioUnitario = lote.CostoUnitario,
                    Estado = true
                };
                _tiendaDbContext.TbInvConsumoLotes.Add(consumo);

                lote.StockDisponible = lote.StockDisponible - consumir;
                _tiendaDbContext.TbInvLotes.Update(lote);

                cantidadRestante -= consumir;
            }

            // Si queda cantidad, la venta se mantiene y el faltante deja el último lote consumido (o el primero) en negativo
            if (cantidadRestante > 0 && lotes.Any())
            {
                var primerLote = ultimoLoteConsumido ?? lotes.First();
                var consumoRestante = cantidadRestante;

                var consumo = new TbInvConsumoLote
                {
                    IdMovimiento = movimiento.Id,
                    IdDetalleVenta = detalle.Id,
                    IdLote = primerLote.Id,
                    Cantidad = consumoRestante,
                    PrecioUnitario = primerLote.CostoUnitario,
                    Estado = true
                };
                _tiendaDbContext.TbInvConsumoLotes.Add(consumo);

                primerLote.StockDisponible = primerLote.StockDisponible - consumoRestante;
                _tiendaDbContext.TbInvLotes.Update(primerLote);
            }
        }
        private async Task<TbInvMovimiento> ObtenerMovimientoVentaAsync(TbVenta venta)
        {
            var movimiento = await _tiendaDbContext.TbInvMovimientos
                .Include(m => m.TbInvConsumoLotes)
                .Where(m => m.Referencia == venta.Documento)
                .Where(m => m.IdTransaccionInventario == venta.IdTransaccion)
                .OrderByDescending(m => m.Id)
                .FirstOrDefaultAsync();

            if (movimiento != null)
                return movimiento;

            if (!venta.IdTransaccion.HasValue)
                throw new ConflictException("La venta no tiene transacción de inventario de origen");

            return await CrearMovimientoInventarioAsync(venta.IdTransaccion.Value, venta.Documento);
        }

        public async Task<bool> EditarVenta(VentaEditarDTO ventaDto)
        {
            await using var transaction = await _tiendaDbContext.Database
                .BeginTransactionAsync(IsolationLevel.Serializable);
            try
            {
                var tbVenta = await _tiendaDbContext.TbVentas
                    .Include(v => v.IdEstadoVentaNavigation)
                    .Include(v => v.TbVenDetalleVenta)
                    .Include(v => v.TbVenPagoVentum)
                        .ThenInclude(p => p!.IdEstadoPagoNavigation)
                    .Include(v => v.TbVenPagoVentum)
                        .ThenInclude(p => p!.TbVenDetallePagos)
                    .FirstOrDefaultAsync(v => v.Id == ventaDto.Id);

                if (tbVenta == null)
                    throw new NotFoundException("Venta no encontrada");

                if (ventaDto.TotalVenta < 0)
                    throw new ConflictException("El total de la venta no puede ser negativo");

                var pago = tbVenta.TbVenPagoVentum;
                if (pago != null)
                {
                    var nombreEstadoPago = pago.IdEstadoPagoNavigation.Nombre;
                    if (nombreEstadoPago.Equals("pagado", StringComparison.OrdinalIgnoreCase))
                        throw new ConflictException("No se puede editar una venta con el pago en estado pagado");

                    var tieneDetallesPagoActivos = pago.TbVenDetallePagos.Any(d => d.Estado);
                    if (ventaDto.TotalVenta < pago.TotalVenta && tieneDetallesPagoActivos)
                    {
                        throw new ConflictException(
                            "No se puede reducir el total de una venta que ya tiene pagos. Se recomienda anular la venta y crear una nueva");
                    }
                }

                var transRev = await _tiendaDbContext.TbInvTransacciones
                    .FirstOrDefaultAsync(t => t.Nombre.ToLower() == "reversion venta");
                var estadoAnteriorReversado = tbVenta.IdEstadoVentaNavigation.Nombre
                    .Equals("Reversada", StringComparison.OrdinalIgnoreCase);

                if ((transRev != null && tbVenta.IdTransaccion == transRev.Id) || estadoAnteriorReversado)
                    throw new ConflictException("No se puede editar una venta ya revertida");

                var movimiento = await ObtenerMovimientoVentaAsync(tbVenta);
                await RestaurarConsumosActivosAsync(movimiento.TbInvConsumoLotes);

                var idsDto = ventaDto.DetalleVentaEditarDto.Select(x => x.Id).ToHashSet();
                var eliminados = tbVenta.TbVenDetalleVenta
                    .Where(x => !idsDto.Contains(x.Id))
                    .ToList();

                foreach (var eliminado in eliminados)
                {
                    var consumosHistoricos = movimiento.TbInvConsumoLotes
                        .Where(c => c.IdDetalleVenta == eliminado.Id)
                        .ToList();
                    _tiendaDbContext.TbInvConsumoLotes.RemoveRange(consumosHistoricos);
                    _tiendaDbContext.TbVenDetalleVenta.Remove(eliminado);
                    tbVenta.TbVenDetalleVenta.Remove(eliminado);
                }

                foreach (var detDto in ventaDto.DetalleVentaEditarDto)
                {
                    var existente = tbVenta.TbVenDetalleVenta.FirstOrDefault(x => x.Id == detDto.Id);
                    if (existente != null)
                    {
                        existente.IdArticulo = detDto.ArticuloId;
                        existente.Cantidad = detDto.Cantidad;
                        existente.Descripcion = detDto.Descripcion;
                        existente.ValorCompra = detDto.ValorCompra;
                        existente.ValorVenta = detDto.ValorVenta;
                    }
                    else
                    {
                        tbVenta.TbVenDetalleVenta.Add(new TbVenDetalleVenta
                        {
                            IdArticulo = detDto.ArticuloId,
                            Cantidad = detDto.Cantidad,
                            Descripcion = detDto.Descripcion,
                            ValorCompra = detDto.ValorCompra,
                            ValorVenta = detDto.ValorVenta
                        });
                    }
                }

                var referenciaAnterior = tbVenta.Documento;
                _mapper.MapeoVentaEdicionDtoAVentaTb(ventaDto, tbVenta);
                var estadoReversado = await _tiendaDbContext.TbVenEstadosVentas
                    .AnyAsync(e => e.Id == ventaDto.IdEstado &&
                                   e.Nombre.ToLower() == "reversada");
                if (estadoReversado && transRev != null)
                    tbVenta.IdTransaccion = transRev.Id;

                if (pago != null)
                {
                    var totalPagado = pago.TbVenDetallePagos
                        .Where(d => d.Estado)
                        .Sum(d => d.Valor);

                    if (totalPagado > ventaDto.TotalVenta)
                        throw new ConflictException("El total pagado no puede superar el total de la venta");

                    pago.TotalVenta = ventaDto.TotalVenta;
                    pago.TotalPagado = totalPagado;
                    pago.SaldoPendiente = ventaDto.TotalVenta - totalPagado;
                    pago.IdEstadoPago = (await ObtenerEstadoPagoAsync(
                        ObtenerNombreEstadoPago(totalPagado, ventaDto.TotalVenta))).Id;
                    pago.FechaPago = totalPagado == ventaDto.TotalVenta
                        ? pago.FechaPago ?? DateTime.Now
                        : null;
                }

                movimiento.Referencia = tbVenta.Documento ?? referenciaAnterior;
                await _tiendaDbContext.SaveChangesAsync();

                if (!estadoReversado)
                {
                    foreach (var detalle in tbVenta.TbVenDetalleVenta)
                        await ConsumirLotesParaDetalleAsync(movimiento, detalle);
                }

                await _tiendaDbContext.SaveChangesAsync();
                await transaction.CommitAsync();
                return true;
            }
            catch
            {
                await transaction.RollbackAsync();
                throw;
            }
        }

        public async Task<List<EstadoVentaDTO>> ListarEstadosVentas()
        {
            List<TbVenEstadosVenta> tbVenEstadosVentas = await this._tiendaDbContext.TbVenEstadosVentas.Where(est => est.EstadoVisual == true).ToListAsync();
            return this._mapper.MapeoListaEstadosVentaTbaAListaEstadosVentaDto(tbVenEstadosVentas);
        }

        public async Task<List<VentaMinDTO>> ListarVentas(DateOnly fechaInicial, DateOnly fechaFinal)
        {
            var inicio = fechaInicial.ToDateTime(TimeOnly.MinValue);
            var fin = fechaFinal.ToDateTime(TimeOnly.MaxValue);
            
            var tbVentas = await this._tiendaDbContext.TbVentas.Where(c => c.FechaVenta >= inicio && c.FechaVenta <= fin)
                .Include(u => u.IdUsuarioCreadorNavigation)
                .ThenInclude(per => per.IdPersonaNavigation)
                .Include(e => e.IdEstadoVentaNavigation)
                .Include(p => p.IdClienteNavigation)
                .ThenInclude(per => per.IdPersonaNavigation)
                .ToListAsync();

            return this._mapper.MapeoListaVentasTbAListaVentasDto(tbVentas);
        }

        public async Task<VentaDTO> ObtenerVenta(int idVenta)
        {
            TbVenta tbVenta= await this._tiendaDbContext.TbVentas
                .Include(u => u.IdUsuarioCreadorNavigation)
                .ThenInclude(p => p.IdPersonaNavigation)
                .ThenInclude(id => id.IdTipoIdentificacionNavigation)
                .Include(prov => prov.IdClienteNavigation)
                .ThenInclude(per => per.IdPersonaNavigation)
                .ThenInclude(dir => dir.TbGrlDireccione)
                .ThenInclude(ciu => ciu.IdCiudadNavigation)
                .Include(est => est.IdEstadoVentaNavigation)
                .Include(det => det.TbVenDetalleVenta)
                    .ThenInclude(art => art.IdArticuloNavigation)
                        .ThenInclude(mar => mar.IdMarcaNavigation)
                .Include(det => det.TbVenDetalleVenta)
                    .ThenInclude(art => art.IdArticuloNavigation)
                        .ThenInclude(tp => tp.IdTipoArticuloNavigation)
                .Include(det => det.TbVenDetalleVenta)
                    .ThenInclude(art => art.IdArticuloNavigation)
                        .ThenInclude(tp => tp.IdUnidadNavigation)
                .FirstOrDefaultAsync(c => c.Id == idVenta);
            if (tbVenta is null)
                throw new NotFoundException("No se encontró la venta!!");

            var ventaDto = this._mapper.MapeoVentaTbAVentaCompletaDto(tbVenta);
            return ventaDto;
        }


       public async Task<bool> ActualizarConsumoInventario(TbVenta ventaTb)
        {
           var inv = new TbInvMovimiento
            {
                Fecha = DateTime.Now,
                IdTransaccionInventario = (int)ventaTb.IdTransaccion, // Asumiendo que 2 es el ID para "Salida" en la tabla de trans
                Referencia = ventaTb.Documento,
                /*TbInvLotes = ventaTb.TbVenDetalleVenta.Select
                (d => new TbInvConsumoLote
                {
                    FechaExpiracion = null,
                    FechaIngreso = DateTime.Now,
                    StockDisponible = d.Cantidad,
                    CostoUnitario = d.ValorCompra,

                }).ToList(),*/
            };
            //await this._inventarioRepository.Crear(inv);
            return true;
        }

        public async Task<bool> ReversarVenta(int id, string documento)
        {
            //Cargar venta por id
            var tbVenta = await _tiendaDbContext.TbVentas
                 .Include(v => v.TbVenPagoVentum)
                     .ThenInclude(p => p.TbVenDetallePagos)
                 .FirstOrDefaultAsync(v => v.Id == id && v.Documento == documento);
             if (tbVenta == null) throw new NotFoundException("Venta no encontrada");
             if (string.IsNullOrWhiteSpace(tbVenta.Documento)) throw new Exception("Documento de la venta inválido");

             // Buscar transacción de reversión
             var transRev = await _tiendaDbContext.TbInvTransacciones
                 .FirstOrDefaultAsync(t => t.Nombre.ToLower() == "reversion venta");
             if (transRev == null) throw new NotFoundException("No existe la transacción 'Reversion Venta'");

             var estadoReversada = await _tiendaDbContext.TbVenEstadosVentas
                 .FirstOrDefaultAsync(e => e.Nombre.ToLower() == "reversada");
             if (estadoReversada == null)
                 throw new NotFoundException("No existe el estado de venta 'Reversada'");

             // Verificar si la venta ya está reversada
             if (tbVenta.IdTransaccion.HasValue && tbVenta.IdTransaccion.Value == transRev.Id)
                 throw new ConflictException("Venta ya reversada");

             // La venta debe tener una transacción origen conocida
             if (!tbVenta.IdTransaccion.HasValue)
                 throw new ConflictException("La venta no tiene transacción de origen para reversión");

             // Buscar movimiento origen por referencia exacta, evitando movimientos que ya sean reversiones
             var movimientoOrigen = await _tiendaDbContext.TbInvMovimientos
                 .Include(m => m.TbInvConsumoLotes)
                 .Where(m => m.Referencia == tbVenta.Documento && m.IdTransaccionInventario != transRev.Id)
                 .OrderByDescending(m => m.Id)
                 .FirstOrDefaultAsync();

             if (movimientoOrigen == null) throw new NotFoundException("Movimiento origen no encontrado para la venta");

             var consumosActivos = movimientoOrigen.TbInvConsumoLotes
                 .Where(c => c.Estado == true)
                 .ToList();
             if (consumosActivos.Count == 0)
                 throw new ConflictException("La venta ya fue reversada");

             using var transaction = await _tiendaDbContext.Database.BeginTransactionAsync(IsolationLevel.Serializable);
             try
             {
                 // Crear movimiento de reversión
                 var movimientoReversion = await CrearMovimientoInventarioAsync(transRev.Id, $"Reversión de venta {tbVenta.Documento} (mov {movimientoOrigen.Id})", movimientoOrigen.Id);

                 // Procesar consumos del movimiento origen
                 foreach (var consumo in consumosActivos)
                 {
                     var lote = await _tiendaDbContext.TbInvLotes.FirstOrDefaultAsync(l => l.Id == consumo.IdLote);
                     if (lote == null)
                     {
                         await transaction.RollbackAsync();
                         throw new NotFoundException($"Lote no encontrado para IdLote {consumo.IdLote}");
                     }

                     lote.StockDisponible += consumo.Cantidad;
                     _tiendaDbContext.TbInvLotes.Update(lote);

                     consumo.Estado = false;
                     _tiendaDbContext.TbInvConsumoLotes.Update(consumo);
                 }

                 var pago = tbVenta.TbVenPagoVentum;

                 if (pago != null)
                 {
                     foreach (var detallePago in pago.TbVenDetallePagos.Where(d => d.Estado))
                         detallePago.Estado = false;

                     pago.TotalPagado = 0;
                     pago.SaldoPendiente = pago.TotalVenta;
                     pago.IdEstadoPago = await _tiendaDbContext.TbVentEstadosPagos
                         .Where(e => e.Estado && e.Nombre.ToLower() == "pendiente")
                         .Select(e => e.Id)
                         .FirstOrDefaultAsync();
                     pago.FechaPago = null;
                 }

                 // Actualizar la venta para indicar que ahora está asociada a la transacción de reversión
                 tbVenta.IdTransaccion = transRev.Id;
                 tbVenta.IdEstadoVenta = estadoReversada.Id;
                 _tiendaDbContext.TbVentas.Update(tbVenta);

                 await _tiendaDbContext.SaveChangesAsync();
                 await transaction.CommitAsync();
                 return true;
             }
             catch
             {
                 await transaction.RollbackAsync();
                 throw;
             }
            return true;
        }
    }
}