using Microsoft.EntityFrameworkCore;
using SistemaTienda.API.Exceptions;
using SistemaTienda.BLL.Servicios.Contrato;
using SistemaTienda.DAL.DBContext;
using SistemaTienda.DAL.Repositorios.Contrato;
using SistemaTienda.DTO;
using SistemaTienda.Model;
using SistemaTienda.Utility;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SistemaTienda.BLL.Servicios
{
    public class CompraService : ICompraServicio
    {
        private readonly TiendaDbContext _tiendaDbContext;
        public readonly IGenericRepository<TbCompra> _compraRepository;
        public readonly IGenericRepository<TbInvMovimiento> _movInventarioRepository;
        public readonly IGenericRepository<TbComDetallesCompra> _detalleRepository;
        private readonly IMapeos _mapper;
        private readonly ICreditoProveedorService _creditoProveedorService;
        public CompraService(TiendaDbContext tiendaDbContext, IGenericRepository<TbCompra> compraRepository, IGenericRepository<TbComDetallesCompra> detalleRepository, IGenericRepository<TbInvMovimiento> movInventarioRepository, IMapeos mapper, ICreditoProveedorService creditoProveedorService)
        {
            _tiendaDbContext = tiendaDbContext;
            _compraRepository = compraRepository;
            _detalleRepository = detalleRepository;
            _movInventarioRepository = movInventarioRepository;
            _mapper = mapper;
            _creditoProveedorService = creditoProveedorService;
        }

        public async Task<List<CompraMinDTO>> BuscarCompraArticulo(string? codigo = null, string? lote = null, int? idArticulo = null)
        {
            codigo = string.IsNullOrWhiteSpace(codigo) ? null : codigo.Trim();
            lote = string.IsNullOrWhiteSpace(lote) ? null : lote.Trim();
            idArticulo = idArticulo is > 0 ? idArticulo : null;

            if (codigo == null && lote == null && idArticulo == null)
                return new List<CompraMinDTO>();

            var detallesQuery = _tiendaDbContext.TbComDetallesCompras
                .AsNoTracking()
                .AsQueryable();

            if (idArticulo.HasValue)
                detallesQuery = detallesQuery.Where(det => det.IdArticulo == idArticulo.Value);

            if (lote != null)
                detallesQuery = detallesQuery.Where(det => det.NumeroLote == lote);

            if (codigo != null)
                detallesQuery = detallesQuery.Where(det => det.Codigo == codigo);

            var idsCompra = await detallesQuery
                .Select(det => det.IdCompra)
                .Distinct()
                .ToListAsync();

            if (idsCompra.Count == 0)
                return new List<CompraMinDTO>();

            var referenciasCompra = await _tiendaDbContext.TbCompras
                .AsNoTracking()
                .Where(compra => idsCompra.Contains(compra.Id))
                .Select(compra => new { compra.Id, Referencia = compra.Documento + "ID" + compra.Id })
                .ToListAsync();

            var referencias = referenciasCompra
                .Select(compra => compra.Referencia)
                .ToList();

            var movimientos = await _tiendaDbContext.TbInvMovimientos
                .AsNoTracking()
                .Where(movimiento => referencias.Contains(movimiento.Referencia!))
                .Include(movimiento => movimiento.IdTransaccionInventarioNavigation)
                .Include(movimiento => movimiento.TbInvLotes)
                .ToListAsync();

            var idsCompraConInventarioDisponible = movimientos
                .Where(movimiento => !string.Equals(
                    movimiento.IdTransaccionInventarioNavigation.Nombre,
                    "reversion compra",
                    StringComparison.OrdinalIgnoreCase))
                .Where(movimiento => movimiento.TbInvLotes.Any(loteInventario =>
                    loteInventario.Estado &&
                    loteInventario.StockDisponible > 0 &&
                    (!idArticulo.HasValue || loteInventario.IdDetalleCompraNavigation.IdArticuloNavigation.Id == idArticulo.Value) &&
                    (lote == null || loteInventario.NumeroLote == lote) &&
                    (codigo == null || loteInventario.Codigo == codigo)))
                .SelectMany(movimiento => referenciasCompra
                    .Where(compra => compra.Referencia == movimiento.Referencia)
                    .Select(compra => compra.Id))
                .Distinct()
                .ToList();

            if (idsCompraConInventarioDisponible.Count == 0)
                return new List<CompraMinDTO>();

            var compras = await _tiendaDbContext.TbCompras
                .AsNoTracking()
                .Where(compra => idsCompraConInventarioDisponible.Contains(compra.Id))
                .Include(compra => compra.IdUsuarioCreadorNavigation)
                    .ThenInclude(usuario => usuario.IdPersonaNavigation)
                .Include(compra => compra.IdEstadoCompraNavigation)
                .Include(compra => compra.IdProveedorNavigation)
                    .ThenInclude(proveedor => proveedor.IdPersonaNavigation)
                .ToListAsync();

            return _mapper.MapeoListaCompraTbAListaCompraDto(compras);
        }

        private async Task ProcesarMovimientoInventario(TbInvMovimiento movimientoOrigen, TbCompra tbCompra, List<TbComDetallesCompra> detallesEliminados)
        {
            await NormalizarFechasExpiracionAsync(tbCompra.TbComDetallesCompras);

            // Crear diccionario de lotes existentes por llave (IdArticulo, NumeroLote, Codigo)
            var lotesExistentes = movimientoOrigen.TbInvLotes.ToDictionary(l => (l.IdDetalleCompraNavigation.IdArticulo, l.NumeroLote ?? string.Empty, l.Codigo ?? string.Empty), l => l);

            // Procesar eliminados: eliminar físicamente los lotes correspondientes a los detalles eliminados
            if (detallesEliminados != null && detallesEliminados.Any())
            {
                foreach (var detEl in detallesEliminados)
                {
                    var keyEl = (detEl.IdArticulo, detEl.NumeroLote ?? string.Empty, detEl.Codigo ?? string.Empty);
                    if (lotesExistentes.TryGetValue(keyEl, out var loteRemover))
                    {
                        // Eliminar lote físicamente
                        movimientoOrigen.TbInvLotes.Remove(loteRemover);
                        _tiendaDbContext.TbInvLotes.Remove(loteRemover);
                        lotesExistentes.Remove(keyEl);
                    }
                }
            }

            // Para cada detalle actual en la compra, actualizar o crear lote en el movimientoOrigen
            foreach (var detalle in tbCompra.TbComDetallesCompras)
            {
                var key = (detalle.IdArticulo, detalle.NumeroLote ?? string.Empty, detalle.Codigo ?? string.Empty);
                if (lotesExistentes.TryGetValue(key, out var lote))
                {
                    // Ajustar cantidad disponible al nuevo valor
                    lote.StockDisponible = detalle.Cantidad;
                    lote.CostoUnitario = detalle.ValorCompra;
                    lote.FechaExpiracion = detalle.FechaExpiracion;
                    _tiendaDbContext.TbInvLotes.Update(lote);
                    lotesExistentes.Remove(key);
                }
                else
                {
                    // Crear nuevo lote asociado al movimiento
                    var nuevoLote = new TbInvLote
                    {
                        NumeroLote = detalle.NumeroLote,
                        CostoUnitario = detalle.ValorCompra,
                        IdDetalleCompra = detalle.Id,
                        Codigo = detalle.Codigo,
                        FechaIngreso = DateTime.Now,
                        FechaExpiracion = detalle.FechaExpiracion,
                        StockDisponible = detalle.Cantidad,
                        StockMinimo = 6,
                        Estado = true,
                        // Relacionar con movimiento
                    };
                    movimientoOrigen.TbInvLotes.Add(nuevoLote);
                    _tiendaDbContext.TbInvLotes.Add(nuevoLote);
                }
            }

            // Los lotes que queden en lotesExistentes ya no existen en la compra: eliminarlos
            foreach (var loteRemover in lotesExistentes.Values)
            {
                movimientoOrigen.TbInvLotes.Remove(loteRemover);
                _tiendaDbContext.TbInvLotes.Remove(loteRemover);
            }

            // Actualizar referencia y fecha del movimiento de inventario (usar formato Documento+"ID"+IdCompra)
            movimientoOrigen.Referencia = tbCompra.Documento + "ID" + tbCompra.Id;
            movimientoOrigen.Fecha = DateTime.Now;
            _tiendaDbContext.TbInvMovimientos.Update(movimientoOrigen);

            await Task.CompletedTask;
        }

        private static List<TbComImpuestoDetalle> MapearImpuestosDetalle(List<DetalleImpuestoCreacionDTO> impuestos)
        {
            return (impuestos ?? [])
                .Select(impuesto => new TbComImpuestoDetalle
                {
                    IdTipoCalculo = impuesto.IdTipoCalculo,
                    Nombre = impuesto.Nombre,
                    Valor = impuesto.Valor
                })
                .ToList();
        }

        public async Task<List<EstadoCompraDTO>> ListarEstadosCompras()
        {
            List<TbComEstadosCompra> tbComEstadosCompras = await this._tiendaDbContext.TbComEstadosCompras.Where(est => est.EstadoVisual == true).ToListAsync();
            var listaComprasDto = this._mapper.MapeoListaEstadosCompraTbaAListaEstadosCompraDto(tbComEstadosCompras);
            return listaComprasDto;
        }

       
        public async Task<List<CompraMinDTO>> ListarCompras(DateOnly fechaInicial, DateOnly fechaFinal)
        {
            var inicio = fechaInicial.ToDateTime(TimeOnly.MinValue);
            var fin = fechaFinal.ToDateTime(TimeOnly.MaxValue);
            var tbCompras = await this._tiendaDbContext.TbCompras.Where(c => c.FechaCompra >= inicio && c.FechaCompra <= fin)
                .Include(u => u.IdUsuarioCreadorNavigation)
                .ThenInclude(per => per.IdPersonaNavigation)
                .Include(e => e.IdEstadoCompraNavigation)
                .Include(p => p.IdProveedorNavigation)
                .ThenInclude(per => per.IdPersonaNavigation)
                .ToListAsync();

            return this._mapper.MapeoListaCompraTbAListaCompraDto(tbCompras);
        }

        public async Task<CompraDTO> ObtenerCompra(int idCompra)
        {   
            TbCompra tbCompra = await this._tiendaDbContext.TbCompras
                .Include(u => u.IdUsuarioCreadorNavigation)
                .ThenInclude(p => p.IdPersonaNavigation)
                .ThenInclude(id => id.IdTipoIdentificacionNavigation)
                .Include(prov => prov.IdProveedorNavigation)
                .ThenInclude(per => per.IdPersonaNavigation)
                .ThenInclude(dir => dir.TbGrlDireccione)
                    .ThenInclude(ciu => ciu.IdCiudadNavigation)
                .Include(est => est.IdEstadoCompraNavigation)
                .Include(art => art.TbComDetallesCompras)
                    .ThenInclude(art => art.IdArticuloNavigation)
                .Include(det => det.TbComDetallesCompras)
                    .ThenInclude(art => art.IdArticuloNavigation)
                        .ThenInclude(imp => imp.TbComArticulosImpuestos)
                            .ThenInclude(ai => ai.IdImpuestoNavigation)
                .Include(det => det.TbComDetallesCompras)
                    .ThenInclude(art=> art.IdArticuloNavigation)
                        .ThenInclude(mar => mar.IdMarcaNavigation)
                .Include(det => det.TbComDetallesCompras)
                    .ThenInclude(art => art.IdArticuloNavigation)
                        .ThenInclude(mar => mar.IdUnidadNavigation)
                .Include(det => det.TbComDetallesCompras)
                    .ThenInclude(art => art.IdArticuloNavigation)
                        .ThenInclude(tp => tp.IdTipoArticuloNavigation)
                .Include(det => det.TbComDetallesCompras)
                    .ThenInclude(imp => imp.TbComImpuestoDetalles)
                .FirstOrDefaultAsync(c => c.Id == idCompra);

            if (tbCompra == null)
                throw new NotFoundException("No se encontró la compra");
                
            var compraDto = this._mapper.MapeoCompraTbACompraCompletaDto(tbCompra);
            return compraDto;
        }

        public async Task<int> RegistrarCompra(CompraCreacionDTO compraDto)
        {
            using var transaction = await _tiendaDbContext.Database.BeginTransactionAsync();
            try
            {
                if (compraDto.IdCredito is > 0)
                    await _creditoProveedorService.VerCredito(compraDto.IdCredito.Value);
                if (compraDto.Documento is null || compraDto.Documento == "") {
                    compraDto.Documento = this.GenerarDocumentoCompra();
                }
                var tbCompra = this._mapper.MapeoCompraCreacionDtoACompraTb(compraDto);
                await this._compraRepository.Crear(tbCompra);
                if (tbCompra.Id == 0)
                    throw new BadRequestException("No se pudo registrar la compra");
                tbCompra = await this._tiendaDbContext.TbCompras.Where(c => c.Id == tbCompra.Id)
                    .Include(usu => usu.IdUsuarioCreadorNavigation)
                        .ThenInclude(per => per.IdPersonaNavigation)
                    .Include(pro => pro.IdProveedorNavigation)
                        .ThenInclude(per => per.IdPersonaNavigation)
                    .Include(est => est.IdEstadoCompraNavigation)
                    .Include(det => det.TbComDetallesCompras)
                        .ThenInclude(art => art.IdArticuloNavigation)
                            .ThenInclude(uni => uni.IdUnidadNavigation)
                    .Include(det => det.TbComDetallesCompras)
                        .ThenInclude(art => art.IdArticuloNavigation)
                            .ThenInclude(uni => uni.IdMarcaNavigation)
                    .Include(det => det.TbComDetallesCompras)
                        .ThenInclude(art => art.IdArticuloNavigation)
                            .ThenInclude(uni => uni.IdTipoArticuloNavigation)
                    .Include(det => det.TbComDetallesCompras)
                        .ThenInclude(imp => imp.TbComImpuestoDetalles).FirstOrDefaultAsync();
                    
                var respInv = await this.AlimentarInventario(tbCompra);
                if (respInv == false)
                    throw new BadRequestException("No se pudo actualizar el inventario");

                if (compraDto.IdCredito is > 0)
                {
                    await _creditoProveedorService.AplicarCreditoCompra(new AplicarCreditoCompraDTO
                    {
                        IdCreditoProveedor = compraDto.IdCredito.Value,
                        IdCompra = tbCompra.Id
                    });
                }

                await transaction.CommitAsync();
                return tbCompra.Id;
            }
            catch
            {
                await transaction.RollbackAsync();
                throw;
            }
        }


        //Generacion de numero de documento
        private string GenerarDocumentoCompra()
        {
            var fechaActual = DateTime.Now;
            var anio = fechaActual.Year.ToString().Substring(2, 2); // Obtener los últimos dos dígitos del año
            var mes = fechaActual.Month.ToString("D2"); // Formatear el mes con dos dígitos
            var dia = fechaActual.Day.ToString("D2"); // Formatear el día con dos dígitos
            // Obtener el último número de documento registrado en la base de datos
            var ultimoDocumento = _tiendaDbContext.TbCompras
                .OrderByDescending(c => c.Id)
                .Select(c => c.Documento)
                .FirstOrDefault();
            int numeroSecuencial = 1; // Valor por defecto si no hay documentos previos
            if (!string.IsNullOrEmpty(ultimoDocumento) && ultimoDocumento.Length >= 8)
            {
                // Extraer la parte secuencial del último documento (los últimos 4 dígitos)
                var parteSecuencial = ultimoDocumento.Substring(6, 4);
                if (int.TryParse(parteSecuencial, out int ultimoNumero))
                {
                    numeroSecuencial = ultimoNumero + 1; // Incrementar el número secuencial
                }
            }
            // Formatear el número secuencial con cuatro dígitos
            var numeroSecuencialFormateado = numeroSecuencial.ToString("D4");
            // Construir el nuevo número de documento
            var nuevoDocumento = $"{anio}{mes}{dia}{numeroSecuencialFormateado}";
            return nuevoDocumento;
        }

        // Nueva sobrecarga: editar movimiento/lotes por idCompra y documento (referencia)

        private async Task<bool> AlimentarInventario(TbCompra tbCompra) {
            await NormalizarFechasExpiracionAsync(tbCompra.TbComDetallesCompras);

            var tbinvMovimiento = new TbInvMovimiento
            {
                Referencia = tbCompra.Documento + "ID" + tbCompra.Id,
                Fecha = DateTime.Now,
                IdTransaccionInventario = tbCompra.IdTransaccion,
                TbInvLotes = tbCompra.TbComDetallesCompras.Select(det => new TbInvLote
                {
                    NumeroLote = det.NumeroLote,
                    CostoUnitario = det.ValorCompra,
                    IdDetalleCompra = det.Id,
                    Codigo = det.Codigo,
                    FechaIngreso = DateTime.Now,
                    FechaExpiracion = det.FechaExpiracion,
                    StockDisponible = det.Cantidad,
                    StockMinimo = 6,
                    Estado = true
                }).ToList()
            };
            await this._movInventarioRepository.Crear(tbinvMovimiento);
            return true;
        }

        private async Task NormalizarFechasExpiracionAsync(IEnumerable<TbComDetallesCompra> detalles)
        {
            var detallesLista = detalles.ToList();
            var idsArticulo = detallesLista
                .Select(detalle => detalle.IdArticulo)
                .Distinct()
                .ToList();

            if (idsArticulo.Count == 0)
                return;

            var perecibilidadPorArticulo = await _tiendaDbContext.TbComArticulos
                .AsNoTracking()
                .Where(articulo => idsArticulo.Contains(articulo.Id))
                .Select(articulo => new { articulo.Id, articulo.Perecible })
                .ToDictionaryAsync(articulo => articulo.Id, articulo => articulo.Perecible);

            foreach (var detalle in detallesLista)
            {
                detalle.FechaExpiracion = perecibilidadPorArticulo.TryGetValue(detalle.IdArticulo, out var perecible) && perecible
                    ? detalle.FechaExpiracion
                    : null;
            }
        }

        public async Task<bool> ReversarCompra(int id)
        {
            // Paso 1: validaciones y búsquedas iniciales
            var tbCompra = await this._tiendaDbContext.TbCompras.Where(c => c.Id == id).FirstOrDefaultAsync();
            if (tbCompra is null)
                throw new NotFoundException("No existe una compra con el id indicado!!!!");
            if (string.IsNullOrWhiteSpace(tbCompra.Documento))
                throw new ConflictException("La compra no tiene documento válido");

            // Obtener id de estado 'Reversada'
            var estadoReversada = await _tiendaDbContext.TbComEstadosCompras.FirstOrDefaultAsync(e => e.Nombre.ToLower() == "reversada");
            if (estadoReversada == null)
                throw new NotFoundException("No existe el estado 'Reversada' en TbComEstadosCompras");

            // Si la compra ya está en estado reversada, no permitir doble reversión
            if (tbCompra.IdEstadoCompra == estadoReversada.Id)
                throw new ConflictException("Compra ya reversada");

            // Obtener transacciones necesarias
            var transReversar = await _tiendaDbContext.TbInvTransacciones.FirstOrDefaultAsync(t => t.Nombre.ToLower() == "reversion compra");
            if (transReversar == null)
                throw new NotFoundException("No existe la transacción 'Reversar Compra'");

            var transReversion = await _tiendaDbContext.TbInvTransacciones.FirstOrDefaultAsync(t => t.Nombre.ToLower() == "reversion compra");
            if (transReversion == null)
                throw new NotFoundException("No existe la transacción 'Reversion compra'");

            // Buscar movimientos asociados por referencia (documento)
            var movimientos = await _tiendaDbContext.TbInvMovimientos
                .Where(m => m.Referencia == $"{tbCompra.Documento}ID{tbCompra.Id}")
                .Include(m => m.TbInvLotes)
                    .ThenInclude(l => l.TbInvConsumoLotes)
                .Include(m => m.TbInvConsumoLotes)
                .ToListAsync();

            if (movimientos == null || !movimientos.Any())
                throw new NotFoundException("No se encontró movimiento origen para la compra");

            // Seleccionar el movimiento origen: preferir aquel cuyo IdTransaccionInventario == tbCompra.IdTransaccion si existe
            var movimientoOrigen = movimientos.FirstOrDefault(m => m.IdTransaccionInventario == tbCompra.IdTransaccion)
                ?? movimientos.First();

            // Verificar que no existan consumos asociados a los lotes de la compra
            var lotesConConsumo = movimientoOrigen.TbInvLotes.Any(l => l.TbInvConsumoLotes != null && l.TbInvConsumoLotes.Any());
            if (lotesConConsumo)
                throw new ConflictException("La compra tiene movimientos de consumo en sus lotes y no se puede reversar");

            // Verificar que no exista ya una reversión para esta referencia
            var existeReversionPrev = movimientos.Any(m => m.IdTransaccionInventario == transReversion.Id || m.IdTransaccionInventario == transReversar.Id);
            if (existeReversionPrev)
                throw new ConflictException("Compra ya tiene reversiones o movimientos relacionados y no puede reversarse");

            // Iniciar transacción
            using (var transaction = _tiendaDbContext.Database.BeginTransaction())
            {
                try
                {
                    // Procesar cambios de inventario en método separado
                    var movimientoReversion = await ProcesarReversionInventarioAsync(movimientoOrigen, tbCompra.Documento, transReversar, transReversion);

                    await _creditoProveedorService.ReversarCreditosCompra(tbCompra.Id);

                    // Actualizar estado de la compra a 'Reversada' (acción relacionada con la compra)
                    tbCompra.IdEstadoCompra = estadoReversada.Id;
                    tbCompra.FechaModificacion = DateTime.Now;
                    tbCompra.IdTransaccion = transReversion.Id;
                    _tiendaDbContext.TbCompras.Update(tbCompra);

                    await _tiendaDbContext.SaveChangesAsync();
                    transaction.Commit();
                    return true;
                }
                catch
                {
                    transaction.Rollback();
                    throw;
                }
            }
            return true;
        }

        /// <summary>
        /// Procesa la reversión en inventario: crea el movimiento de reversión (sin lotes), marca lotes y consumos del movimiento origen
        /// y actualiza el IdTransaccionInventario del movimiento origen a la transacción de reversión.
        /// Esta operación asume que la transacción externa ya fue iniciada y la entidad movimientoOrigen ya fue cargada con sus relaciones.
        /// </summary>
        private async Task<TbInvMovimiento> ProcesarReversionInventarioAsync(TbInvMovimiento movimientoOrigen, string referenciaCompra, TbInvTransacciones transReversar, TbInvTransacciones transReversion)
        {
            // Crear nuevo movimiento de reversión sin crear lotes
            var movimientoReversion = new TbInvMovimiento
            {
                IdMovimientoOrigen = movimientoOrigen.Id,
                IdTransaccionInventario = transReversar.Id,
                Referencia = $"{referenciaCompra}ID{movimientoOrigen.Id}",
                Fecha = DateTime.Now
            };
            _tiendaDbContext.TbInvMovimientos.Add(movimientoReversion);
            await _tiendaDbContext.SaveChangesAsync();

            // Marcar lotes del movimiento origen como Estado = false (si el campo existe)
            foreach (var lote in movimientoOrigen.TbInvLotes)
            {
                lote.Estado = false;
                _tiendaDbContext.TbInvLotes.Update(lote);
            }

            // Marcar consumos relacionados (si existieran) como reversados
            foreach (var consumo in movimientoOrigen.TbInvConsumoLotes)
            {
                consumo.Estado = false;
                _tiendaDbContext.TbInvConsumoLotes.Update(consumo);
            }

            // Cambiar el IdTransaccionInventario del movimiento origen a la transacción de 'Reversion compra'
            movimientoOrigen.IdTransaccionInventario = transReversion.Id;
            _tiendaDbContext.TbInvMovimientos.Update(movimientoOrigen);

            return movimientoReversion;
        }

        public async Task<bool> EditarCompra(CompraEditarDTO compraEditarDTO)
        {
            using var transaction = await _tiendaDbContext.Database.BeginTransactionAsync();
            try
            {
                var tbCompra = await this._tiendaDbContext.TbCompras.Where(c => c.Id == compraEditarDTO.Id)
                    .Include(det => det.TbComDetallesCompras)
                        .ThenInclude(det => det.TbComImpuestoDetalles)
                    .Include(est => est.IdEstadoCompraNavigation)
                    .FirstOrDefaultAsync();
                    
                if (tbCompra == null)
                    throw new NotFoundException("No existe la compra indicada");
                if(tbCompra.IdEstadoCompraNavigation.Nombre.ToUpper() == "REVERSADA")
                {
                    throw new ConflictException("No se puede editar una compra ya reversada!!");
                }
                // Cargar movimientos de inventario asociados a la referencia (documento)
                var movimientos = await _tiendaDbContext.TbInvMovimientos
                    .Where(m => m.Referencia == (tbCompra.Documento + "ID" + tbCompra.Id))
                    .Include(m => m.IdTransaccionInventarioNavigation)
                    .Include(m => m.TbInvLotes)
                        .ThenInclude(l => l.TbInvConsumoLotes)
                    .Include(m => m.TbInvLotes)
                        .ThenInclude(l => l.TbInvDevolucionLotes)
                    .Include(m => m.TbInvConsumoLotes)
                    .Include(m => m.TbInvDevolucionLotes)
                    .ToListAsync();

                TbInvMovimiento movimientoOrigen = null;
                if (movimientos != null && movimientos.Any())
                {
                    movimientoOrigen = movimientos.FirstOrDefault(m => m.IdTransaccionInventario == tbCompra.IdTransaccion) ?? movimientos.First();

                    // Obtener transacción de reversion venta si existe
                    var transReversionVenta = await _tiendaDbContext.TbInvTransacciones.FirstOrDefaultAsync(t => t.Nombre.ToLower() == "reversion venta");

                    // Si el movimiento origen tiene consumos, no se puede editar
                    bool movimientoTieneConsumos = (movimientoOrigen.TbInvConsumoLotes != null && movimientoOrigen.TbInvConsumoLotes.Any())
                        || movimientoOrigen.TbInvLotes.Any(l => l.TbInvConsumoLotes != null && l.TbInvConsumoLotes.Any());
                    if (movimientoTieneConsumos)
                        throw new ConflictException("No se puede editar la compra: existen consumos por venta relacionados.");

                    bool movimientoTieneDevoluciones = (movimientoOrigen.TbInvDevolucionLotes != null && movimientoOrigen.TbInvDevolucionLotes.Any())
                        || movimientoOrigen.TbInvLotes.Any(l => l.TbInvDevolucionLotes != null && l.TbInvDevolucionLotes.Any());
                    if (movimientoTieneDevoluciones)
                        throw new ConflictException("No se puede editar la compra: existen devoluciones relacionadas.");

                    if (movimientoOrigen.IdTransaccionInventarioNavigation?.Nombre.Contains("reversion", StringComparison.OrdinalIgnoreCase) == true)
                        throw new ConflictException("No se puede editar la compra: el movimiento ya está reversado.");

                    // Si existe algún movimiento que tenga IdMovimientoOrigen apuntando al movimientoOrigen -> no permitir edición
                    var movimientosRelacionados = await _tiendaDbContext.TbInvMovimientos.Where(m => m.IdMovimientoOrigen == movimientoOrigen.Id).ToListAsync();
                    if (movimientosRelacionados.Any())
                        throw new ConflictException("No se puede editar la compra: existen movimientos relacionados al movimiento de inventario.");

                    // Si existe una venta reversada relacionada (movimiento con transacción 'Reversion Venta')
                    if (transReversionVenta != null && movimientos.Any(m => m.IdTransaccionInventario == transReversionVenta.Id))
                        throw new ConflictException("No se puede editar la compra: existe una venta reversada relacionada.");
                }

                // Aplicar eliminados/actualizaciones/creaciones en detalles de la compra
                var idsDto = compraEditarDTO.DetalleComprasEditarDto.Select(x => x.Id).ToList();
                var eliminados = tbCompra.TbComDetallesCompras.Where(x => !idsDto.Contains(x.Id)).ToList();

                foreach (var e in eliminados)
                {
                    var impuestosDetalle = await _tiendaDbContext.TbComImpuestoDetalles
                        .Where(x => x.IdDetalleCompra == e.Id)
                        .ToListAsync();

                    _tiendaDbContext.TbComImpuestoDetalles.RemoveRange(impuestosDetalle);
                    _tiendaDbContext.TbComDetallesCompras.Remove(e);
                    tbCompra.TbComDetallesCompras.Remove(e);
                }

                foreach (var detDto in compraEditarDTO.DetalleComprasEditarDto)
                {
                    var existente = tbCompra.TbComDetallesCompras.FirstOrDefault(x => x.Id == detDto.Id);
                    if (existente != null)
                    {
                        // actualizar
                        existente.IdArticulo = detDto.ArticuloId;
                        existente.Cantidad = detDto.Cantidad;
                        existente.Descripcion = detDto.Descripcion;
                        existente.ValorCompra = detDto.ValorCompra;
                        existente.ValorVenta = detDto.ValorVenta;
                        existente.ValorTotal = detDto.ValorTotal;
                        existente.FechaExpiracion = detDto.FechaCaducidad;
                        existente.NumeroLote = detDto.NumeroLote;
                        existente.Codigo = detDto.Codigo;

                        var impuestosExistentes = existente.TbComImpuestoDetalles?.ToList() ?? [];
                        if (impuestosExistentes.Any())
                        {
                            _tiendaDbContext.TbComImpuestoDetalles.RemoveRange(impuestosExistentes);
                        }

                        existente.TbComImpuestoDetalles = MapearImpuestosDetalle(detDto.Impuestos);
                    }
                    else
                    {
                        // nuevo
                        tbCompra.TbComDetallesCompras.Add(new TbComDetallesCompra
                        {
                            IdArticulo = detDto.ArticuloId,
                            Cantidad = detDto.Cantidad,
                            Codigo = detDto.Codigo,
                            FechaExpiracion = detDto.FechaCaducidad,
                            NumeroLote = detDto.NumeroLote,
                            Descripcion = detDto.Descripcion,
                            ValorCompra = detDto.ValorCompra,
                            ValorVenta = detDto.ValorVenta,
                            ValorTotal = detDto.ValorTotal,
                            TbComImpuestoDetalles = MapearImpuestosDetalle(detDto.Impuestos)
                        });
                    }
                }

                // Mapear campos de la compra y actualizar fecha de modificación
                this._mapper.MapeoCompraEdicionDtoACompraTb(compraEditarDTO, tbCompra);
                tbCompra.FechaModificacion = DateTime.Now;

                var resp = await this._compraRepository.Editar(tbCompra);
                if (resp == false)
                    throw new BadRequestException("No se pudo editar la compra!!");

                // Si existe movimiento de inventario asociado, actualizar sus lotes para reflejar los cambios en la compra
                if (movimientoOrigen != null)
                {
                    await ProcesarMovimientoInventario(movimientoOrigen, tbCompra, eliminados);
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

        public async Task<List<CompraMinDTO>> ListaCompraDevolucion(string busquedaCompra)
        {
            var tbCompras = await this._tiendaDbContext.TbCompras.Where(com => com.Documento == busquedaCompra || com.Id == Convert.ToInt32(busquedaCompra))
                .Include(u => u.IdUsuarioCreadorNavigation)
                .ThenInclude(per => per.IdPersonaNavigation)
                .Include(e => e.IdEstadoCompraNavigation)
                .Include(p => p.IdProveedorNavigation)
                .ThenInclude(per => per.IdPersonaNavigation)
                .ToListAsync();
            return this._mapper.MapeoListaCompraTbAListaCompraDto(tbCompras);
        }

        public async Task<List<DetalleCompraDTO>> ListarDetallesCompras(int idCompra)
        {
            // Obtener la compra para construir la referencia usada en movimientos de inventario
            var tbCompra = await _tiendaDbContext.TbCompras.Where(c => c.Id == idCompra).FirstOrDefaultAsync();
            if (tbCompra == null)
                return new List<DetalleCompraDTO>();

            var referencia = tbCompra.Documento + "ID" + idCompra;

            // Buscar movimientos de inventario asociados a la compra por la referencia
            var movimientos = await _tiendaDbContext.TbInvMovimientos
                .Where(m => m.Referencia == referencia)
                .Include(m => m.TbInvLotes)
                    .ToListAsync();

            // Obtener todos los lotes con stock disponible mayor a cero
            var lotes = movimientos.SelectMany(m => m.TbInvLotes)
                .Where(l => l.StockDisponible > 0)
                .ToList();

            // Obtener los detalles de compra originales para usar el valor de compra registrado
            var detallesCompra = await _tiendaDbContext.TbComDetallesCompras.Where(d => d.IdCompra == idCompra).
                Include(imp => imp.TbComImpuestoDetalles).ToListAsync();

            // Mapear lotes a DetalleCompraDTO usando el mapeador y los detalles de compra para tomar el precio
            var listaDto = this._mapper.MapeoListaLotesTbAListaDetallesCompraDto(lotes, idCompra, detallesCompra);
            return listaDto;
        }
    }
}
