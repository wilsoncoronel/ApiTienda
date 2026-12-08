
using Microsoft.Identity.Client;
using SistemaTienda.DTO;
using SistemaTienda.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SistemaTienda.Utility
{
    public interface IMapeos
    {
        TbVenta MapeoVentaAVentaCreacion(VentaCreacionDTO ventaCreacionDto);
        TbVenDetalleVenta MapeoDetalleVentaCreacionDtoADetalleVenta(DetalleVentaCreacionDTO detalleVentaCreacionDto);
        UsuarioDTO MapeoUsuarioTbAUsuarioDto(TbSisUsuario usuarioTb);
        SesionDTO MapeoUsuarioDtoASesionDto(TbSisUsuario usuarioTb);
        TbSisUsuario MapeoUsuarioCreacionDtoATbUsuario(UsuarioCreacionDTO usuarioCreacionDto);
        List<UsuarioDTO> MapeoArrayUsuarioTbAUsuarioDto(IEnumerable<TbSisUsuario> usuariosListTb);
        TbComArticulo MapeoArticuloCreacionDtoAArticuloTb(ArticuloCreacionDTO articuloCreacionDto);
        TbComArticulo MapeoArticuloDtoAArticuloTb(ArticuloDTO articuloDto);
        void MapeoUsuarioEdicionDtoATbUsuario(UsuarioEditarDTO usuarioEditarDTO, TbSisUsuario usuarioTb);
        TbCompra MapeoCompraCreacionDtoACompraTb(CompraCreacionDTO compraCreacionDto);
        TbComDetallesCompra MapeoDetalleCompraCreacionDtoADetalleCompraDto(DetalleCompraCreacionDTO detalleComraCreacionDto);
        TbComProveedores MapeoProveedorDtoAProveedorTb(ProveedorCreacionDTO provedorCreacion);
        void MapeoProveedorEditarDtoAProveedorTb(ProveedorEditarDTO provedorEditar, TbComProveedores proveedoresTb);
        void MapeoCompraEdicionDtoACompraTb(CompraEditarDTO compraEditarDto, TbCompra compraTb);
        List<CompraMinDTO> MapeoListaCompraTbAListaCompraDto(List<TbCompra> listaResultado);
        CompraMinDTO MapeoCompraTbACompraDto(TbCompra compraTb);
        CompraDTO MapeoCompraTbACompraCompletaDto(TbCompra compraTb);
        PermisosRolDTO MapeoTbSisPermisorRolAPermisosRolDTO(TbSisPermisosRol permisosRolTb);
        List<PermisosRolDTO> MapeoListaTbSisPermisosRolAPermisosRolDTO(IEnumerable<TbSisPermisosRol> listaPermisosRolTb);
        List<ArticuloDTO> MapeoListaArticulosDto(List<TbComArticulo> listaArticulosTb, bool esVenta = false);
        ArticuloDTO MapeoArticuloTbAArticuloDto(TbComArticulo articuloTb, bool esVenta);
        ProveedorDTO MapeoProveedorTbAProveedorDto(TbComProveedores provedorTb);
        EstadoCompraDTO MapeoEstadosCompraTbaAEstadosCompraDto(TbComEstadosCompra EstadosTb);
        List<EstadoCompraDTO> MapeoListaEstadosCompraTbaAListaEstadosCompraDto(List<TbComEstadosCompra> ListaEstadosDto);
        TbVenta MapeoVentaCreacionDtoAVentaTb(VentaCreacionDTO ventaCreacionDto);
        TbVenDetalleVenta MapeoDetalleVentaCreacionDtoADetalleVentaDto(DetalleVentaCreacionDTO detalleVentaCreacionDto);
        EstadoVentaDTO MapeoEstadosVentaTbaAEstadosVentaDto(TbVenEstadosVenta EstadosTb);
        List<EstadoVentaDTO> MapeoListaEstadosVentaTbaAListaEstadosVentaDto(List<TbVenEstadosVenta> ListaEstadosDto);
        void MapeoVentaEdicionDtoAVentaTb(VentaEditarDTO ventaEditarDto, TbVenta ventaTb);
        ClienteDTO MapeoClienteTbAClienteDto(TbComCliente clienteTb);
        List<VentaMinDTO> MapeoListaVentasTbAListaVentasDto(List<TbVenta> listaResultado);
        VentaMinDTO MapeoVentaTbAVentaDto(TbVenta ventaTb);
        VentaDTO MapeoVentaTbAVentaCompletaDto(TbVenta ventaTb);
        TbComCliente MapeoCLienteDtoAClienteTb(ClienteCreacionDTO clienteCreacion);
        List<TipoIdentificacionDTO> MapeoListTiposIdentificacionTbaAListaTiposIDentificacionDto(List<TbGrlTipoIdentificacion> listaTiposIden);
        TipoIdentificacionDTO MapeoTipoIdentificacionTbaATipoIdentificacionDto(TbGrlTipoIdentificacion TipoIdentificacionTb);
        CiudadDTO MapeoCiudadTbaACiudadDto(TbGrlCiudades CiudadTb);
        List<CiudadDTO> MapeoListaCiudadesTbaAListaCiudadesDto(List<TbGrlCiudades> ListaCiudadesDto);
        List<ClienteDTO> MapeoListaClientesTbaAListaClientesDto(List<TbComCliente> clientesListTb);
        List<ProveedorDTO> MapeoProveedorTbListaAProveedorDtoLista(List<TbComProveedores> listProvedorTb);
        List<TbComArticulo> MapeoListaArticulosCreacionAListaArticulosTb(List<ArticuloCreacionDTO> articulosCreacionDto);
        List<ArticuloDTO> MapeoListaArticulosDtoVentas(List<TbComArticulo> listaArticulosTb);
        ArticuloDTO MapeoArticuloTbAArticuloDtoVentas(TbComArticulo articuloTb);
        TbComMarca MapeoMarcaCreacionDtoAMarcaTb(MarcaCreacionDTO marcaDto);
        MarcaDTO MapeoMarcaTbAMarcaDto(TbComMarca marcaTb);
        List<MarcaDTO> MapeoListasMarcaTbAListaMarcaDto(List<TbComMarca> listaMarcasTb);
        TbComTiposArticulo MapeoTipoArticuloDtoATipoArticuloTb(TipoArticuloCreacionDTO tipoArticuloDto);
        TipoArticuloDTO MapeoTipoArticuloTbATipoArticuloDto(TbComTiposArticulo tipoArticuloTb);
        List<TipoArticuloDTO> MapeoListasTipoArticulosTbAListaTipoArticulosDto(List<TbComTiposArticulo> listaTiposArticulosTb);
        List<ImpuestoDTO> MapeoListaImpuestosTbAListaImpuestosDto(List<TbComImpuesto> listaImpuestosTb);
        ImpuestoDTO MapeoImpuestoTbAImpuestoDto(TbComImpuesto impuestoTb);
        List<EstadoImpuestoDTO> MapeoListaEstadosImpuestosTbAListaEstadosImpuestosDto(List<TbComEstadosImpuesto> listaEstadImpDTO);
        EstadoImpuestoDTO MapeoEstadoImpuestoTbAEstadoImpuestoDto(TbComEstadosImpuesto estaTb);
        TbComImpuesto MapeoImpuestoDtoAImpuestoTb(ImpuestoCrearDTO ImpuestoCreacionDTO);
        // InventarioDTO MapeoInventarioTbaAInventarioDto(TbInvInventarioLote inventarioTb);
        List<InventarioLoteDTO> MapeoListaDetallesLotesTbAListaDetallesLotesDto(List<TbInvLote> ListaDetallesInv);
        List<DetalleCompraDTO> MapeoListaLotesTbAListaDetallesCompraDto(List<TbInvLote> listaLotes, int idCompra);
        List<DetalleCompraDTO> MapeoListaLotesTbAListaDetallesCompraDto(List<TbInvLote> listaLotes, int idCompra, List<TbComDetallesCompra> detallesCompra);
        List<MovimientoDTO> MapeoListaMovimientosTbAListaMovimientosDto(List<TbInvMovimiento> listaMovimientosTb);
        List<CodigoArticuloDTO> MapeoListaArticulosDto(List<TbComCodigosArticulos> ListaCodigos);
        CodigoArticuloDTO MapeoCodigoTbACodigoDTO(TbComCodigosArticulos codigoTb);
        TransaccionInventarioDTO MapeoTransaccionInventarioTbADto(TbInvTransacciones transaccionTb);
        List<InventarioLoteDTO> MapeoListaDetallesConsumosTbAListaDetallesConsumosDto(List<TbInvConsumoLote> ListaDetallesInv);
        InventarioLoteDTO MapeoDetalleConsumosTbADetalleConsumosDto(TbInvConsumoLote detalleInvTb);
        TbComPorcentajeGanancia MapeoPorcentajeCreacionDtoAPorcentajeTb(PorcentajeGananciaCreacionDTO porcentajeDto);
        List<PorcentajeGananciaDTO> MapeoListasPorcentajeTbAListaPorcentajeDto(List<TbComPorcentajeGanancia> listaPorcentajesTb);
        List<ArticuloDTO> MapeoListaArticulosDtoPrincipal(List<TbComArticulo> listaArticulosTb);
        TbComUnidadesMedida MapeoUnidadCreacionDtoAUnidadTb(UnidadCreacionDTO unidadDto);
        List<UnidadMedidaDTO> MapeoListaUnidadTbAListaUnidadDto(List<TbComUnidadesMedida> listaUnidadesTb);
        UnidadMedidaDTO MapeoUnidadTbAUnidadDto(TbComUnidadesMedida unidadTb);
        List<ArticuloCompraDTO> MapeoArticulosCompras(List<TbComArticulo> articulos);
        List<ArticuloVentaDTO> MapeoArticulosVentas(List<TbInvLote> lotes);
        ArticuloDTO MapeoArticuloTbAArticuloDto(TbComArticulo articuloTb);
        List<ArticuloVentaDTO> MapeoArticulosDevolucion(List<TbInvLote> lotes);
    }
    public class Mapeos : IMapeos
    {
        private DateTime FechaGrl = DateTime.Now;
        public List<ArticuloCompraDTO> MapeoArticulosCompras(List<TbComArticulo> articulos) {
            return articulos.Select(a => new ArticuloCompraDTO
            {
                Id = a.Id,
                Nombre = $"{a.Nombre} Id: {a.Id} {a.Descripcion ?? string.Empty} Mar: {a.IdMarcaNavigation.Nombre} Tip: {a.IdTipoArticuloNavigation.Nombre} Uni: {a.IdUnidadNavigation.Nombre.TrimEnd()} {a.UnidadValor} {a.ValorCompra}$"
            }).ToList();
        }
        
        public List<ArticuloVentaDTO> MapeoArticulosVentas(List<TbInvLote> lotes)
        {
            return lotes.Select(lote => new ArticuloVentaDTO
            {
                Id = lote.IdDetalleCompraNavigation.IdArticuloNavigation.Id,
                Nombre = $"{lote.IdDetalleCompraNavigation.IdArticuloNavigation.IdMarcaNavigation.Nombre} {lote.IdDetalleCompraNavigation.IdArticuloNavigation.Nombre} Id: {lote.IdDetalleCompraNavigation.IdArticuloNavigation.Id} {lote.IdDetalleCompraNavigation.IdArticuloNavigation.Descripcion ?? string.Empty} Tip: {lote.IdDetalleCompraNavigation.IdArticuloNavigation.IdTipoArticuloNavigation.Nombre} Uni: {lote.IdDetalleCompraNavigation.IdArticuloNavigation.IdUnidadNavigation.Nombre.TrimEnd()} {lote.IdDetalleCompraNavigation.IdArticuloNavigation.UnidadValor} {lote.IdDetalleCompraNavigation.IdArticuloNavigation.ValorVenta}$",
                Lote = lote.NumeroLote.Trim(),
                Codigo = lote.Codigo.Trim() ?? string.Empty
            }).ToList();
        }

        public List<ArticuloVentaDTO> MapeoArticulosDevolucion(List<TbInvLote> lotes)
        {
            return lotes.Select(lote => new ArticuloVentaDTO
            {
                Id = lote.IdDetalleCompraNavigation.IdArticuloNavigation.Id,
                Nombre = $"{lote.IdDetalleCompraNavigation.IdArticuloNavigation.IdMarcaNavigation.Nombre} {lote.IdDetalleCompraNavigation.IdArticuloNavigation.Nombre} Id: {lote.IdDetalleCompraNavigation.IdArticuloNavigation.Id} {lote.IdDetalleCompraNavigation.IdArticuloNavigation.Descripcion ?? string.Empty} Tip: {lote.IdDetalleCompraNavigation.IdArticuloNavigation.IdTipoArticuloNavigation.Nombre} Uni: {lote.IdDetalleCompraNavigation.IdArticuloNavigation.IdUnidadNavigation.Nombre.TrimEnd()} {lote.IdDetalleCompraNavigation.IdArticuloNavigation.UnidadValor} {lote.IdDetalleCompraNavigation.IdArticuloNavigation.ValorCompra}$",
                Lote = lote.NumeroLote.Trim(),
                Codigo = lote.Codigo.Trim() ?? string.Empty
            }).ToList();
        }
        public TransaccionInventarioDTO MapeoTransaccionInventarioTbADto(TbInvTransacciones transaccionTb)
        {
            return new TransaccionInventarioDTO
            {
                Id = transaccionTb.Id,
                Nombre = transaccionTb.Nombre
            };
        }

        public List<DetalleCompraDTO> MapeoListaLotesTbAListaDetallesCompraDto(List<TbInvLote> listaLotes, int idCompra)
        {
            return listaLotes.Select(l => this.MapeoLoteTbADetalleCompraDto(l, idCompra, null)).ToList();
        }

        public List<DetalleCompraDTO> MapeoListaLotesTbAListaDetallesCompraDto(List<TbInvLote> listaLotes, int idCompra, List<TbComDetallesCompra> detallesCompra)
        {
            return listaLotes.Select(l =>
            {
                var detalle = detallesCompra?.FirstOrDefault(d => (d.NumeroLote != null && d.NumeroLote == l.NumeroLote) || d.IdArticulo == l.IdDetalleCompraNavigation.IdArticulo);
                return this.MapeoLoteTbADetalleCompraDto(l, idCompra, detalle);
            }).ToList();
        }

        public DetalleCompraDTO MapeoLoteTbADetalleCompraDto(TbInvLote loteTb, int idCompra)
        {
            return this.MapeoLoteTbADetalleCompraDto(loteTb, idCompra, null);
        }

        public DetalleCompraDTO MapeoLoteTbADetalleCompraDto(TbInvLote loteTb, int idCompra, TbComDetallesCompra? detalleCompra)
        {
            // Si se proporcionó un detalle de compra, usar su ValorCompra; en caso contrario, usar el costo del lote
            var valorCompra = detalleCompra != null ? detalleCompra.ValorCompra : loteTb.CostoUnitario;
            var id = detalleCompra?.Id ?? 0;
            var descripcion = detalleCompra?.Descripcion ?? loteTb.IdDetalleCompraNavigation?.IdArticuloNavigation?.Descripcion ?? loteTb.NumeroLote;
            var valorVenta = detalleCompra != null ? detalleCompra.ValorVenta : loteTb.IdDetalleCompraNavigation?.IdArticuloNavigation?.ValorVenta ?? 0;

            return new DetalleCompraDTO
            {
                Id = id,
                IdCompra = idCompra,
                IdArticulo = loteTb.IdDetalleCompraNavigation.IdArticulo,
                Lote = loteTb.NumeroLote,
                Codigo = loteTb.Codigo,
                Descripcion = descripcion,
                Cantidad = (int)loteTb.StockDisponible,
                ValorCompra = valorCompra,
                ValorVenta = valorVenta,
                ValorTotal = valorCompra * loteTb.StockDisponible,
                ArticuloDTO = loteTb.IdDetalleCompraNavigation?.Id != null ? this.MapeoArticuloTbAArticuloDtoDevolucion(loteTb.IdDetalleCompraNavigation.IdArticuloNavigation, false) : new ArticuloDTO { Id = loteTb.IdDetalleCompraNavigation?.IdArticulo ?? 0, Nombre = loteTb.NumeroLote ?? string.Empty, Descripcion = loteTb.IdDetalleCompraNavigation?.IdArticuloNavigation?.Descripcion ?? string.Empty, ValorCompra = 0, ValorVenta = 0 },
                FechaCaducidad = loteTb.FechaExpiracion?.ToDateTime(TimeOnly.MinValue),
                Impuestos = detalleCompra.TbComImpuestoDetalles.Select(imp => new DetalleImpuestoDTO { Id = imp.Id, 
                Nombre = imp.Nombre, IdTipoCalculo = imp.IdTipoCalculo, Valor = imp.Valor, IdDetalleCompra = imp.IdDetalleCompra}).ToList()
            };
        }
            
        public List<CodigoArticuloDTO> MapeoListaArticulosDto(List<TbComCodigosArticulos> ListaCodigos)
        {
            return ListaCodigos.Select(cod => this.MapeoCodigoTbACodigoDTO(cod)).ToList();
        }
            
        public CodigoArticuloDTO MapeoCodigoTbACodigoDTO(TbComCodigosArticulos codigoTb)
        {
            return new CodigoArticuloDTO
            {
                Id = codigoTb.Id,
                IdArticulo = codigoTb.IdArticulo,
                Codigo = codigoTb.Codigo
            };
        }
            
        public List<InventarioLoteDTO> MapeoListaDetallesLotesTbAListaDetallesLotesDto(List<TbInvLote> ListaDetallesInv)
        {
            return ListaDetallesInv.Select(det => this.MapeoDetalleLotesTbADetalleLotesDto(det)).ToList();
        }
        public InventarioLoteDTO MapeoDetalleLotesTbADetalleLotesDto(TbInvLote detalleInvTb)
        {
            return new InventarioLoteDTO
            {
                Id = detalleInvTb.Id,
                IdArticulo = detalleInvTb.IdDetalleCompraNavigation.IdArticulo,
                StockDisponible = detalleInvTb.StockDisponible,
                ArticuloDTO = new ArticuloMinDTO
                {
                    Id = detalleInvTb.IdDetalleCompraNavigation.IdArticuloNavigation.Id,
                    Nombre = $"{detalleInvTb.IdDetalleCompraNavigation.IdArticuloNavigation.IdMarcaNavigation.Nombre} {detalleInvTb.IdDetalleCompraNavigation.IdArticuloNavigation.Nombre} UNI: {detalleInvTb.IdDetalleCompraNavigation.IdArticuloNavigation.IdUnidadNavigation.Nombre.Trim()} {detalleInvTb.IdDetalleCompraNavigation.IdArticuloNavigation.UnidadValor}",
                    Descripcion = detalleInvTb.IdDetalleCompraNavigation.IdArticuloNavigation.Descripcion,
                    ArticulosImpuestosDTO = detalleInvTb.IdDetalleCompraNavigation.IdArticuloNavigation.TbComArticulosImpuestos.Select(ai => new ArticuloImpuestoDTO
                    {
                        ImpuestoDTO = new ImpuestoDTO
                        {
                            Id = ai.IdImpuestoNavigation.Id,
                            Nombre = ai.IdImpuestoNavigation.Nombre,
                            Valor = ai.IdImpuestoNavigation.Valor,
                            IdTipoCalculo = ai.IdImpuestoNavigation.IdTipoCalculo,

                        }
                    }).ToList(),
                    Papeleria = detalleInvTb.IdDetalleCompraNavigation.IdArticuloNavigation.Papeleria,
                    ValorCompra = detalleInvTb.IdDetalleCompraNavigation.IdArticuloNavigation.ValorCompra,
                    ValorVenta = detalleInvTb.IdDetalleCompraNavigation.IdArticuloNavigation.ValorVenta,
                },
                CostoUnitario = detalleInvTb.CostoUnitario,
                FechaExpiracion = detalleInvTb.FechaExpiracion,
                Codigo = detalleInvTb.Codigo,
                FechaIngreso = detalleInvTb.FechaIngreso ?? null,
                NumeroLote = detalleInvTb.NumeroLote,
                StockMinimo = detalleInvTb.StockMinimo,
                Estado = detalleInvTb.Estado
            };
        }

        public List<InventarioLoteDTO> MapeoListaDetallesConsumosTbAListaDetallesConsumosDto(List<TbInvConsumoLote> ListaDetallesInv)
        {
            return ListaDetallesInv.Select(det => this.MapeoDetalleConsumosTbADetalleConsumosDto(det)).ToList();
        }
        public InventarioLoteDTO MapeoDetalleConsumosTbADetalleConsumosDto(TbInvConsumoLote detalleInvTb)
        {
            return new InventarioLoteDTO
            {
                Id = detalleInvTb.Id,
                IdArticulo = detalleInvTb.IdDetalleVentaNavigation.IdArticuloNavigation.Id,
                StockDisponible = detalleInvTb.Cantidad,
                ArticuloDTO = new ArticuloMinDTO
                {
                    Id = detalleInvTb.IdDetalleVentaNavigation.IdArticulo,
                    Nombre = $"{detalleInvTb.IdDetalleVentaNavigation.IdArticuloNavigation.IdMarcaNavigation.Nombre} {detalleInvTb.IdDetalleVentaNavigation.IdArticuloNavigation.Nombre} {detalleInvTb.IdDetalleVentaNavigation.IdArticuloNavigation.IdUnidadNavigation.Nombre} {detalleInvTb.IdDetalleVentaNavigation.IdArticuloNavigation.UnidadValor}",
                    Descripcion = detalleInvTb.IdDetalleVentaNavigation.IdArticuloNavigation.Descripcion,
                    ArticulosImpuestosDTO = detalleInvTb.IdDetalleVentaNavigation.IdArticuloNavigation.TbComArticulosImpuestos.Select(ai => new ArticuloImpuestoDTO
                    {
                        Id = ai.Id,
                        IdArticulo = ai.IdArticulo,
                        IdImpuesto = ai.IdImpuesto,
                        Estado = ai.Estado,
                        ImpuestoDTO = new ImpuestoDTO
                        {
                            Id = ai.IdImpuestoNavigation.Id,
                            Nombre = ai.IdImpuestoNavigation.Nombre,
                            IdTipoCalculo = ai.IdImpuestoNavigation.IdTipoCalculo,
                            TipoImpuestoDTO = new TipoImpuestoDTO
                            {
                                Id = ai.IdImpuestoNavigation.IdTipoCalculoNavigation.Id,
                                TipoCalculo = ai.IdImpuestoNavigation.IdTipoCalculoNavigation.TipoCalculo,
                                Estado = ai.IdImpuestoNavigation.IdTipoCalculoNavigation.Estado,
                                EstadoVisual = ai.IdImpuestoNavigation.IdTipoCalculoNavigation.EstadoVisual,
                            },
                            Valor = ai.IdImpuestoNavigation.Valor
                        }
                    }).ToList(),

                    Papeleria = detalleInvTb.IdDetalleVentaNavigation.IdArticuloNavigation.Papeleria,
                },
                CostoUnitario = detalleInvTb.PrecioUnitario,
                FechaExpiracion = detalleInvTb.IdLoteNavigation.FechaExpiracion ?? null,
                Codigo = detalleInvTb.IdLoteNavigation.Codigo ?? "SIN CODIGO",
                FechaIngreso = detalleInvTb.IdLoteNavigation.FechaIngreso ?? null,
                NumeroLote = detalleInvTb.IdLoteNavigation.NumeroLote ?? null,
                StockMinimo = detalleInvTb.Cantidad,
                Estado = (bool)detalleInvTb.Estado,
            };
        }

        public List<MovimientoDTO> MapeoListaMovimientosTbAListaMovimientosDto(List<TbInvMovimiento> movimientoTb)
        {
            return movimientoTb.Select(mov => this.MapeoMovimientoTbAMovimientoDto(mov)).ToList();
        }

        public MovimientoDTO MapeoMovimientoTbAMovimientoDto(TbInvMovimiento movimientoTb)
        {
            return new MovimientoDTO
            {
                Id = movimientoTb.Id,
                FechaIngreso = movimientoTb.Fecha,
                TransaccionDTO = new TransaccionInventarioDTO
                {
                    Id = movimientoTb.IdTransaccionInventarioNavigation.Id,
                    Nombre = movimientoTb.IdTransaccionInventarioNavigation.Nombre,
                },
                Referencia = movimientoTb.Referencia,
            };
        }
        public List<EstadoImpuestoDTO> MapeoListaEstadosImpuestosTbAListaEstadosImpuestosDto(List<TbComEstadosImpuesto> listaEstadImpDTO)
        {
            return listaEstadImpDTO.Select(est => this.MapeoEstadoImpuestoTbAEstadoImpuestoDto(est)).ToList();
        }

        public EstadoImpuestoDTO MapeoEstadoImpuestoTbAEstadoImpuestoDto(TbComEstadosImpuesto estaTb)
        {
            return new EstadoImpuestoDTO
            {
                Id = estaTb.Id,
                Nombre = estaTb.Nombre,
                EstadoVisual = estaTb.EstadoVisual,
            };
        }

        public List<ImpuestoDTO> MapeoListaImpuestosTbAListaImpuestosDto(List<TbComImpuesto> listaImpuestosTb)
        {
            return listaImpuestosTb.Select(imp => this.MapeoImpuestoTbAImpuestoDto(imp)).ToList();
        }

        //MapeoImpuestoTbAImpuestoDto
        public TbComImpuesto MapeoImpuestoDtoAImpuestoTb(ImpuestoCrearDTO ImpuestoCreacionDTO)
        {
            return new TbComImpuesto
            {
                Nombre = ImpuestoCreacionDTO.Nombre,
                IdTipoCalculo = ImpuestoCreacionDTO.IdTipoCalculo,
                Valor = ImpuestoCreacionDTO.Valor,
                Estado = ImpuestoCreacionDTO.Estado,
            };
        }

       
        public ImpuestoDTO MapeoImpuestoTbAImpuestoDto(TbComImpuesto impuestoTb)
            {
                return new ImpuestoDTO
                {
                    Id = impuestoTb.Id,
                    Nombre = impuestoTb.Nombre,
                    Estado = impuestoTb.Estado,
                    IdTipoCalculo = impuestoTb.IdTipoCalculo,
                    TipoImpuestoDTO = new TipoImpuestoDTO
                    {
                        Id = impuestoTb.IdTipoCalculoNavigation.Id,
                        TipoCalculo = impuestoTb.IdTipoCalculoNavigation.TipoCalculo,
                        Estado = impuestoTb.IdTipoCalculoNavigation.Estado,
                        EstadoVisual = impuestoTb.IdTipoCalculoNavigation.EstadoVisual,
                    },
                    Valor = impuestoTb.Valor,
                };
            }

            public TbComTiposArticulo MapeoTipoArticuloDtoATipoArticuloTb(TipoArticuloCreacionDTO tipoArticuloDto)
            {
                return new TbComTiposArticulo
                {
                    Nombre = tipoArticuloDto.Nombre,
                    Descripcion = tipoArticuloDto.Descripcion,
                    EstadoVisual = tipoArticuloDto.EstadoVisual,
                };
            }

            public TipoArticuloDTO MapeoTipoArticuloTbATipoArticuloDto(TbComTiposArticulo tipoArticuloTb)
            {
                return new TipoArticuloDTO
                {
                    Id = tipoArticuloTb.Id,
                    Nombre = tipoArticuloTb.Nombre,
                    Descripcion = tipoArticuloTb.Descripcion,
                    EstadoVisual = tipoArticuloTb.EstadoVisual,
                };
            }
            public List<TipoArticuloDTO> MapeoListasTipoArticulosTbAListaTipoArticulosDto(List<TbComTiposArticulo> listaTiposArticulosTb)
            {
                return listaTiposArticulosTb.Select(mar => this.MapeoTipoArticuloTbATipoArticuloDto(mar)).ToList();
            }

            public TbComMarca MapeoMarcaCreacionDtoAMarcaTb(MarcaCreacionDTO marcaDto)
            {
                return new TbComMarca
                {
                    Nombre = marcaDto.Nombre,
                    Descripcion = marcaDto.Descripcion,
                    EstadoVisual = marcaDto.EstadoVisual,
                };
            }

            public TbComUnidadesMedida MapeoUnidadCreacionDtoAUnidadTb(UnidadCreacionDTO unidadDto)
            {
                return new TbComUnidadesMedida
                {
                    Nombre = unidadDto.Nombre,
                    Estado = true,
                    EstadoVisual = true,
                };
            }

        public TbComPorcentajeGanancia MapeoPorcentajeCreacionDtoAPorcentajeTb(PorcentajeGananciaCreacionDTO porcentajeDto)
            {
                return new TbComPorcentajeGanancia
                {
                    PorcentajeGanancia = porcentajeDto.PorcentajeGanancia,
                    Valor = porcentajeDto.Valor,
                    EstadoVisual = porcentajeDto.EstadoVisual,
                };
            }

            public List<PorcentajeGananciaDTO> MapeoListasPorcentajeTbAListaPorcentajeDto(List<TbComPorcentajeGanancia> listaPorcentajesTb)
            {
                return listaPorcentajesTb.Select(por => this.MapeoPorcentajeTbAPorcentajeDto(por)).ToList();
            }

            public PorcentajeGananciaDTO MapeoPorcentajeTbAPorcentajeDto(TbComPorcentajeGanancia porcentajeTb)
            {
                return new PorcentajeGananciaDTO
                {
                    Id = porcentajeTb.Id,
                    PorcentajeGanancia = porcentajeTb.PorcentajeGanancia,
                    Valor = porcentajeTb.Valor,
                    EstadoVisual = porcentajeTb.EstadoVisual,
                };
            }

            public List<MarcaDTO> MapeoListasMarcaTbAListaMarcaDto(List<TbComMarca> listaMarcasTb)
            {
                return listaMarcasTb.Select(mar => this.MapeoMarcaTbAMarcaDto(mar)).ToList();
            }

            public List<UnidadMedidaDTO> MapeoListaUnidadTbAListaUnidadDto(List<TbComUnidadesMedida> listaUnidadesTb)
            {
                return listaUnidadesTb.Select(mar => this.MapeoUnidadTbAUnidadDto(mar)).ToList();
            }

            public UnidadMedidaDTO MapeoUnidadTbAUnidadDto(TbComUnidadesMedida unidadTb)
            {
                return new UnidadMedidaDTO
                {
                    Id = unidadTb.Id,
                    Nombre = unidadTb.Nombre.TrimEnd(),
                    Estado = unidadTb.Estado,
                    EstadoVisual = unidadTb.EstadoVisual,
                };
            }
            public MarcaDTO MapeoMarcaTbAMarcaDto(TbComMarca marcaTb)
            {
                return new MarcaDTO
                {
                    Id = marcaTb.Id,
                    Nombre = marcaTb.Nombre,
                    Descripcion = marcaTb.Descripcion,
                    EstadoVisual = marcaTb.EstadoVisual,
                };
            }
            public List<ClienteDTO> MapeoListaClientesTbaAListaClientesDto(List<TbComCliente> clientesListTb)
            {
                return clientesListTb.Select(cli => this.MapeoClienteTbAClienteDto(cli)).ToList();
            }
            public CiudadDTO MapeoCiudadTbaACiudadDto(TbGrlCiudades CiudadTb)
            {
                return new CiudadDTO
                {
                    Id = CiudadTb.Id,
                    Nombre = CiudadTb.Nombre,
                };
            }

            public List<CiudadDTO> MapeoListaCiudadesTbaAListaCiudadesDto(List<TbGrlCiudades> ListaCiudadesDto)
            {

                return ListaCiudadesDto.Select(est => this.MapeoCiudadTbaACiudadDto(est)).ToList();
            }

            public List<EstadoCompraDTO> MapeoListaEstadosCompraTbaAListaEstadosCompraDto(List<TbComEstadosCompra> ListaEstadosDto)
            {

                return ListaEstadosDto.Select(est => this.MapeoEstadosCompraTbaAEstadosCompraDto(est)).ToList();
            }

            public EstadoCompraDTO MapeoEstadosCompraTbaAEstadosCompraDto(TbComEstadosCompra EstadosTb)
            {
                return new EstadoCompraDTO
                {
                    Id = EstadosTb.Id,
                    Nombre = EstadosTb.Nombre,
                };
            }

            public EstadoVentaDTO MapeoEstadosVentaTbaAEstadosVentaDto(TbVenEstadosVenta EstadosTb)
            {
                return new EstadoVentaDTO
                {
                    Id = EstadosTb.Id,
                    Nombre = EstadosTb.Nombre,
                };
            }

            public List<TipoIdentificacionDTO> MapeoListTiposIdentificacionTbaAListaTiposIDentificacionDto(List<TbGrlTipoIdentificacion> listaTiposIden)
            {
                return listaTiposIden.Select(tip => this.MapeoTipoIdentificacionTbaATipoIdentificacionDto(tip)).ToList();
            }


            public TipoIdentificacionDTO MapeoTipoIdentificacionTbaATipoIdentificacionDto(TbGrlTipoIdentificacion TipoIdentificacionTb)
            {
                return new TipoIdentificacionDTO
                {
                    Id = TipoIdentificacionTb.Id,
                    Nombre = TipoIdentificacionTb.Nombre,
                };
            }

            public List<EstadoVentaDTO> MapeoListaEstadosVentaTbaAListaEstadosVentaDto(List<TbVenEstadosVenta> ListaEstadosDto)
            {

                return ListaEstadosDto.Select(est => this.MapeoEstadosVentaTbaAEstadosVentaDto(est)).ToList();
            }

            public List<TbComArticulo> MapeoListaArticulosCreacionAListaArticulosTb(List<ArticuloCreacionDTO> articulosCreacionDto)
            {
                return articulosCreacionDto.Select(a => this.MapeoArticuloCreacionDtoAArticuloTb(a)).ToList();
            }

            public TbComArticulo MapeoArticuloCreacionDtoAArticuloTb(ArticuloCreacionDTO articuloCreacionDto)
            {
                var articuloTb = new TbComArticulo
                {
                    Descripcion = articuloCreacionDto.Descripcion,
                    FechaCaducidad = articuloCreacionDto.FechaCaducidad,
                    FechaCreacion = articuloCreacionDto.FechaCreacion,
                    Estado = articuloCreacionDto.Estado,
                    EstadoVisual = articuloCreacionDto.EstadoVisual,
                    IdPorcentajeGanancia = articuloCreacionDto.IdPorcentajeGanancia,
                    Nombre = articuloCreacionDto.Nombre,
                    IdUnidad = articuloCreacionDto.IdUnidad,
                    ValorCompra = articuloCreacionDto.ValorCompra,
                    UnidadValor = articuloCreacionDto.UnidadValor,
                    ValorVenta = articuloCreacionDto.ValorVenta,
                    IdTipoArticulo = articuloCreacionDto.IdTipoArticulo,
                    IdMarca = articuloCreacionDto.IdMarca,
                    IdUsuarioCreador = articuloCreacionDto.IdUsuarioCreador,
                    Papeleria = articuloCreacionDto.Papeleria,
                    TbComArticulosImpuestos = this.ImpuestosId(articuloCreacionDto.Impuestos)
                };
                return articuloTb;
            }
            
            public List<TbComArticulosImpuesto> ImpuestosId(List<int> listaImpuestos)
            {
                return listaImpuestos.Select(i => this.MapeoImpuestoDtoIdImpuestoTb(i)).ToList();
            }

            public TbComArticulosImpuesto MapeoImpuestoDtoIdImpuestoTb(int imp)
            {
                return new TbComArticulosImpuesto
                {
                    IdImpuesto = imp,
                    Estado = true
                };
            }
            public TbComArticulo MapeoArticuloDtoAArticuloTb(ArticuloDTO articuloDto)
            {
                var articuloTb = new TbComArticulo
                {
                    Id = articuloDto.Id,
                    Descripcion = articuloDto.Descripcion,
                    Estado = articuloDto.Estado,
                    EstadoVisual = articuloDto.EstadoVisual,
                    TbComArticulosImpuestos = articuloDto.ArticulosImpuestosDTO.Select(ai => new TbComArticulosImpuesto
                    {
                        Id = ai.Id,
                        IdImpuesto = ai.IdImpuesto,
                        Estado = ai.Estado
                    }).ToList(),
                    Nombre = articuloDto.Nombre,
                    IdUnidadNavigation = new TbComUnidadesMedida
                    {
                        Id = articuloDto.IdUnidad,
                        Nombre = articuloDto.Nombre
                    },
                    ValorCompra = articuloDto.ValorCompra,
                    UnidadValor = articuloDto.UnidadValor,
                    ValorVenta = articuloDto.ValorVenta,
                    IdTipoArticuloNavigation = new TbComTiposArticulo
                    {
                        Id = articuloDto.IdTipoArticulo,
                        Descripcion = articuloDto.TipoArticuloDTO.Descripcion,
                        Nombre = articuloDto.TipoArticuloDTO.Nombre,
                    },
                    Papeleria = articuloDto.Papeleria
                };
                return articuloTb;
            }

        public ArticuloDTO MapeoArticuloTbAArticuloDto(TbComArticulo articuloTb)
        {
            var articuloDto = new ArticuloDTO
            {
                Id = articuloTb.Id,
                Descripcion = articuloTb.Descripcion,
                Estado = articuloTb.Estado,
                EstadoVisual = articuloTb.EstadoVisual,

                // Fechas
                FechaCreacion = articuloTb.FechaCreacion,

                FechaActualizacion = articuloTb.FechaActualizacion.HasValue
                    ? articuloTb.FechaActualizacion.Value
                    : DateTime.MinValue,

                FechaCaducidad = articuloTb.FechaCaducidad.HasValue
                    ? articuloTb.FechaCaducidad.Value
                    : DateTime.MinValue,

                // Impuestos
                ArticulosImpuestosDTO = articuloTb.TbComArticulosImpuestos
                    .Select(ai => new ArticuloImpuestoMinDTO
                    {
                        Id = ai.Id,
                        IdImpuesto = ai.IdImpuesto,

                        ImpuestoDTO = new ImpuestoDTO
                        {
                            Id = ai.IdImpuestoNavigation.Id,
                            Nombre = ai.IdImpuestoNavigation.Nombre,
                            IdTipoCalculo = ai.IdImpuestoNavigation.IdTipoCalculo,
                            TipoImpuestoDTO = new TipoImpuestoDTO
                            {
                                Id = ai.IdImpuestoNavigation.IdTipoCalculoNavigation.Id,
                                TipoCalculo = ai.IdImpuestoNavigation.IdTipoCalculoNavigation.TipoCalculo,
                                Estado = ai.IdImpuestoNavigation.IdTipoCalculoNavigation.Estado,
                                EstadoVisual = ai.IdImpuestoNavigation.IdTipoCalculoNavigation.EstadoVisual,
                            },
                            Valor = ai.IdImpuestoNavigation.Valor
                        },

                        Estado = ai.Estado
                    })
                    .ToList(),

                Nombre = $"{articuloTb.IdMarcaNavigation.Nombre} {articuloTb.Nombre} {articuloTb.IdUnidadNavigation.Nombre.Trim()} {articuloTb.UnidadValor}",

                // Unidad de medida
                UnidadMedidaDto = new UnidadMedidaDTO
                {
                    Id = articuloTb.IdUnidad,
                    Nombre = articuloTb.IdUnidadNavigation.Nombre
                },

                // Valores
                ValorCompra = articuloTb.ValorCompra,
                UnidadValor = articuloTb.UnidadValor,
                ValorVenta = articuloTb.ValorVenta,

                // Marca
                MarcaDTO = new MarcaDTO
                {
                    Id = articuloTb.IdMarca,
                    Nombre = articuloTb.IdMarcaNavigation.Nombre
                },

                // Porcentaje de ganancia
                PorcentajeDTO = new PorcentajeGananciaDTO
                {
                    Id = articuloTb.IdPorcentajeGananciaNavigation.Id,
                    PorcentajeGanancia = articuloTb.IdPorcentajeGananciaNavigation.PorcentajeGanancia,
                    Valor = articuloTb.IdPorcentajeGananciaNavigation.Valor
                },

                // Tipo de artículo
                TipoArticuloDTO = new TipoArticuloDTO
                {
                    Id = articuloTb.IdTipoArticulo,
                    Descripcion = articuloTb.IdTipoArticuloNavigation.Descripcion,
                    Nombre = articuloTb.IdTipoArticuloNavigation.Nombre
                },

                Papeleria = articuloTb.Papeleria
            };

            return articuloDto;
        }

        public List<ArticuloDTO> MapeoListaArticulosDtoVentas(List<TbComArticulo> listaArticulosTb)
            {
                return listaArticulosTb.Select(a => this.MapeoArticuloTbAArticuloDtoVentas(a)).ToList();
            }
            public ArticuloDTO MapeoArticuloTbAArticuloDtoVentas(TbComArticulo articuloTb)
            {
                var articuloDto = new ArticuloDTO
                {
                    Id = articuloTb.Id,
                    Descripcion = articuloTb.Descripcion,
                    Estado = articuloTb.Estado,
                    EstadoVisual = articuloTb.EstadoVisual,
                    IdPorcentajeGanancia = articuloTb.IdPorcentajeGanancia,
                    PorcentajeDTO = articuloTb.IdPorcentajeGananciaNavigation != null ? new PorcentajeGananciaDTO
                    {
                        Id = articuloTb.IdPorcentajeGananciaNavigation.Id,
                        PorcentajeGanancia = articuloTb.IdPorcentajeGananciaNavigation.PorcentajeGanancia,
                        Valor = articuloTb.IdPorcentajeGananciaNavigation.Valor,
                        EstadoVisual = articuloTb.IdPorcentajeGananciaNavigation.EstadoVisual,
                    } : null,
                    ArticulosImpuestosDTO = articuloTb.TbComArticulosImpuestos.Select(ai => new ArticuloImpuestoMinDTO
                    {
                        Id = ai.Id,
                        IdImpuesto = ai.IdImpuesto,
                        Estado = ai.Estado,
                        ImpuestoDTO = new ImpuestoDTO
                        {
                            Id = ai.IdImpuestoNavigation.Id,
                            Nombre = ai.IdImpuestoNavigation.Nombre,
                            IdTipoCalculo = ai.IdImpuestoNavigation.IdTipoCalculo,
                            Valor = ai.IdImpuestoNavigation.Valor
                        }
                    }).ToList(),
                    Nombre = $"{articuloTb.Nombre} {articuloTb.IdMarcaNavigation.Nombre } {articuloTb.IdUnidadNavigation.Nombre.TrimEnd()} {articuloTb.UnidadValor} {articuloTb.IdMarcaNavigation.Nombre} PRECIO {articuloTb.ValorVenta}$".Trim(),
                    IdUnidad = articuloTb.IdUnidad,
                    ValorCompra = articuloTb.ValorCompra,
                    UnidadValor = articuloTb.UnidadValor,
                    ValorVenta = articuloTb.ValorVenta,
                    FechaActualizacion = articuloTb.FechaActualizacion ?? articuloTb.FechaCreacion,
                    FechaCaducidad = articuloTb.FechaCaducidad,
                    FechaCreacion = articuloTb.FechaCreacion,
                    TipoArticuloDTO = new TipoArticuloDTO
                    {
                        Id = articuloTb.IdTipoArticulo,
                        Descripcion = articuloTb.IdTipoArticuloNavigation.Descripcion,
                        Nombre = articuloTb.IdTipoArticuloNavigation.Nombre,
                    },
                    MarcaDTO = new MarcaDTO
                    {
                        Id = articuloTb.IdMarcaNavigation.Id,
                        Descripcion = articuloTb.IdMarcaNavigation.Descripcion,
                        Nombre = articuloTb.IdMarcaNavigation.Nombre,
                    },
                    Papeleria = articuloTb.Papeleria
                };
                return articuloDto;
            }

            public ArticuloDTO MapeoArticuloTbAArticuloDtoDevolucion(TbComArticulo articuloTb, bool esVenta)
            {
                var articuloDto = new ArticuloDTO
                {
                    Id = articuloTb.Id,
                    Descripcion = articuloTb.Descripcion,
                    Estado = articuloTb.Estado,
                    EstadoVisual = articuloTb.EstadoVisual,
                    Nombre = !esVenta? $"{articuloTb.Nombre} Valor Com: {articuloTb.ValorCompra}, Uni: {articuloTb.UnidadValor}".Trim(): $"{articuloTb.Nombre} Valor Vent: {articuloTb.ValorVenta}".Trim(),
                    IdUnidad = articuloTb.IdUnidad,
                    ValorCompra = articuloTb.ValorCompra,
                    UnidadValor = articuloTb.UnidadValor,
                    ValorVenta = articuloTb.ValorVenta,
                    FechaActualizacion = articuloTb.FechaActualizacion ?? articuloTb.FechaCreacion,
                    FechaCaducidad = articuloTb.FechaCaducidad,
                    FechaCreacion = articuloTb.FechaCreacion,
                    Papeleria = articuloTb.Papeleria
                };
                return articuloDto;
            }

            public ArticuloDTO MapeoArticuloTbAArticuloDto(TbComArticulo articuloTb, bool esVenta)
            {
                var articuloDto = new ArticuloDTO
                {
                    Id = articuloTb.Id,
                    Descripcion = articuloTb.Descripcion,
                    Estado = articuloTb.Estado,
                    EstadoVisual = articuloTb.EstadoVisual,
                    ArticulosImpuestosDTO = articuloTb.TbComArticulosImpuestos.Select(ai => new ArticuloImpuestoMinDTO
                    {
                        Id = ai.Id,
                        IdImpuesto = ai.IdImpuesto,
                        Estado = ai.Estado,
                        ImpuestoDTO = new ImpuestoDTO
                        {
                            Id = ai.IdImpuestoNavigation.Id,
                            Nombre = ai.IdImpuestoNavigation.Nombre,
                            IdTipoCalculo = ai.IdImpuestoNavigation.IdTipoCalculo,
                            Valor = ai.IdImpuestoNavigation.Valor
                        }
                    }).ToList(),
                    Nombre = !esVenta? $"{articuloTb.Nombre} {articuloTb.IdMarcaNavigation.Nombre} Valor Com: {articuloTb.ValorCompra}, Uni: {articuloTb.UnidadValor} {articuloTb.IdUnidadNavigation.Nombre}".Trim(): $"{articuloTb.Nombre} Valor Vent: {articuloTb.ValorVenta}, Uni: {articuloTb.UnidadValor} {articuloTb.IdUnidadNavigation.Nombre.TrimEnd()}".Trim(),
                    IdUnidad = articuloTb.IdUnidad,
                    ValorCompra = articuloTb.ValorCompra,
                    UnidadValor = articuloTb.UnidadValor,
                    ValorVenta = articuloTb.ValorVenta,
                    FechaActualizacion = articuloTb.FechaActualizacion ?? articuloTb.FechaCreacion,
                    FechaCaducidad = articuloTb.FechaCaducidad,
                    FechaCreacion = articuloTb.FechaCreacion,
                    TipoArticuloDTO = new TipoArticuloDTO
                    {
                        Id = articuloTb.IdTipoArticulo,
                        Descripcion = articuloTb.IdTipoArticuloNavigation.Descripcion,
                        Nombre = articuloTb.IdTipoArticuloNavigation.Nombre,
                    },
                    MarcaDTO = new MarcaDTO
                    {
                        Id = articuloTb.IdMarcaNavigation.Id,
                        Descripcion = articuloTb.IdMarcaNavigation.Descripcion,
                        Nombre = articuloTb.IdMarcaNavigation.Nombre,
                    },
                    PorcentajeDTO = new PorcentajeGananciaDTO
                    {
                        Id = articuloTb.IdPorcentajeGananciaNavigation?.Id ?? 0,
                        PorcentajeGanancia = articuloTb.IdPorcentajeGananciaNavigation?.PorcentajeGanancia ?? "",
                        Valor = articuloTb.IdPorcentajeGananciaNavigation?.Valor ?? 0
                    },
                    Papeleria = articuloTb.Papeleria
                };
                return articuloDto;
            }

        public ArticuloDTO MapeoArticuloTbAArticuloDtoPrincipal(TbComArticulo articuloTb)
        {
            var articuloDto = new ArticuloDTO
            {
                Id = articuloTb.Id,
                Descripcion = articuloTb.Descripcion,
                Estado = articuloTb.Estado,
                EstadoVisual = articuloTb.EstadoVisual,
                ArticulosImpuestosDTO = articuloTb.TbComArticulosImpuestos.Select(ai => new ArticuloImpuestoMinDTO
                {
                    Id = ai.Id,
                    IdImpuesto = ai.IdImpuesto,
                    Estado = ai.Estado,
                    ImpuestoDTO = new ImpuestoDTO
                    {
                        Id = ai.IdImpuestoNavigation.Id,
                        Nombre = ai.IdImpuestoNavigation.Nombre,
                        IdTipoCalculo = ai.IdImpuestoNavigation.IdTipoCalculo,
                        Valor = ai.IdImpuestoNavigation.Valor
                    }
                }).ToList(),
                Nombre = articuloTb.Nombre,
                IdUnidad = articuloTb.IdUnidad,
                ValorCompra = articuloTb.ValorCompra,
                UnidadValor = articuloTb.UnidadValor,
                ValorVenta = articuloTb.ValorVenta,
                FechaActualizacion = articuloTb.FechaActualizacion ?? articuloTb.FechaCreacion,
                FechaCaducidad = articuloTb.FechaCaducidad,
                FechaCreacion = articuloTb.FechaCreacion,
                TipoArticuloDTO = new TipoArticuloDTO
                {
                    Id = articuloTb.IdTipoArticulo,
                    Descripcion = articuloTb.IdTipoArticuloNavigation.Descripcion,
                    Nombre = articuloTb.IdTipoArticuloNavigation.Nombre,
                },
                MarcaDTO = new MarcaDTO
                {
                    Id = articuloTb.IdMarcaNavigation.Id,
                    Descripcion = articuloTb.IdMarcaNavigation.Descripcion,
                    Nombre = articuloTb.IdMarcaNavigation.Nombre,
                },
                PorcentajeDTO = new PorcentajeGananciaDTO
                {
                    Id = articuloTb.IdPorcentajeGananciaNavigation?.Id ?? 0,
                    PorcentajeGanancia = articuloTb.IdPorcentajeGananciaNavigation?.PorcentajeGanancia ?? "",
                    Valor = articuloTb.IdPorcentajeGananciaNavigation?.Valor ?? 0
                },

                UnidadMedidaDto = new UnidadMedidaDTO
                {
                    Id = articuloTb.IdUnidadNavigation?.Id ?? 0,
                    Nombre = articuloTb.IdUnidadNavigation?.Nombre ?? "",
                    Estado = articuloTb.IdUnidadNavigation?.Estado ?? false
                },
                Papeleria = articuloTb.Papeleria
            };
            return articuloDto;
        }

            public List<ArticuloDTO> MapeoListaArticulosDto(List<TbComArticulo> listaArticulosTb, bool esVenta = false)
            {
                return listaArticulosTb.Select(a => this.MapeoArticuloTbAArticuloDto(a, esVenta)).ToList();
            }

            public List<ArticuloDTO> MapeoListaArticulosDtoPrincipal(List<TbComArticulo> listaArticulosTb)
            {
                return listaArticulosTb.Select(a => this.MapeoArticuloTbAArticuloDtoPrincipal(a)).ToList();
            }


        public SesionDTO MapeoUsuarioDtoASesionDto(TbSisUsuario usuarioTb)
            {
                var sesionDto = new SesionDTO
                {
                    Id = usuarioTb.Id,
                    Usuario = usuarioTb.IdPersonaNavigation.Mail,
                    Clave = usuarioTb.Password,
                    RolDto = new RolDTO
                    {
                        Id = usuarioTb.IdRol,
                        Nombre = usuarioTb.IdRolNavigation.Nombre
                    },
                };
                return sesionDto;
            }
            public SesionDTO MapeoUsuarioTbASesionDto(TbSisUsuario usuarioTb)
            {
                var sesionDto = new SesionDTO
                {
                    Id = usuarioTb.Id,
                    Usuario = usuarioTb.IdPersonaNavigation.Mail,
                    Clave = usuarioTb.Password,
                    RolDto = new RolDTO
                    {
                        Id = usuarioTb.IdRol,
                        Nombre = usuarioTb.IdRolNavigation.Nombre
                    },
                };
                return sesionDto;
            }
            public TbPedidos MapeoPedidoDtoATbPedido(PedidoDTO pedidoDto)
            {
                return new TbPedidos
                {
                    Id = pedidoDto.Id,
                    Descripcion = pedidoDto.Descripcion,
                    Estado = pedidoDto.Estado,
                    IdUsuarioCreador = pedidoDto.IdUsuarioCreador,
                    IdEstadoPedidoNavigation = new TbPedEstadosPedido
                    {
                        Id = pedidoDto.EstadoPedidoDto.Id,
                        Nombre = pedidoDto.EstadoPedidoDto.Nombre,
                    },
                    TbPedDetallesPedidos = pedidoDto.DetallePedidoDto.Select(d => new TbPedDetallesPedido
                    {
                        Id = d.Id,
                        Cantidad = d.Cantidad,
                        Descripcion = d.Descripcion,
                        IdArticuloNavigation = new TbComArticulo
                        {
                            Id = d.ArticuloDTO.Id,
                            Estado = d.ArticuloDTO.Estado,
                            Nombre = d.ArticuloDTO.Nombre,
                            IdUnidadNavigation = new TbComUnidadesMedida
                            {
                                Id = d.ArticuloDTO.UnidadMedidaDto.Id,
                                Nombre = d.ArticuloDTO.UnidadMedidaDto.Nombre
                            },
                            UnidadValor = d.ArticuloDTO.UnidadValor,
                            TbComArticulosImpuestos = d.ArticuloDTO.ArticulosImpuestosDTO.Select(ai => new TbComArticulosImpuesto
                            {
                                Id = ai.Id,
                                IdImpuesto = ai.IdImpuesto,
                                Estado = ai.Estado
                            }).ToList(),
                            ValorCompra = d.ArticuloDTO.ValorCompra,
                        }
                    }).ToList(),
                };
            }
            /* public DetallePedido MapeoDetallePedidoDtoADetallePedido(DetallePedidoDTO detallePedidoDto){
                 return new DetallePedido
                 {
                     Id = detallePedidoDto.Id,
                     Articulo = new Articulo
                     {
                         Id = detallePedidoDto.ArticuloDTO.Id,
                         Codigo = detallePedidoDto.ArticuloDTO.Codigo,
                         Descripcion = detallePedidoDto.ArticuloDTO.Descripcion,
                         Marca = new Marca
                         {
                             Id = detallePedidoDto.ArticuloDTO.MarcaDTO.Id,
                             Descripcion = detallePedidoDto.ArticuloDTO.MarcaDTO.Descripcion,
                             Nombre = detallePedidoDto.ArticuloDTO.MarcaDTO.Nombre,
                             Estado = detallePedidoDto.ArticuloDTO.MarcaDTO.Estado
                         },
                         Estado = detallePedidoDto.ArticuloDTO.Estado,
                         Nombre = detallePedidoDto.ArticuloDTO.Nombre,
                         FechaCaducidad = detallePedidoDto.ArticuloDTO.FechaCaducidad,
                         EstadoVisual = detallePedidoDto.ArticuloDTO.EstadoVisual,
                         ImpuestoArticulo = new ImpuestoArticulo
                         {
                             Id = detallePedidoDto.ArticuloDTO.ImpuestoArticuloDto.Id,
                             Descripcion = detallePedidoDto.ArticuloDTO.ImpuestoArticuloDto.Descripcion,
                             ValorImpuesto = detallePedidoDto.ArticuloDTO.ImpuestoArticuloDto.ValorImpuesto,
                             Nombre = detallePedidoDto.ArticuloDTO.ImpuestoArticuloDto.Nombre,
                         },
                         Unidad = detallePedidoDto.ArticuloDTO.Unidad,
                         FechaCreacion = detallePedidoDto.ArticuloDTO.FechaCaducidad,
                         UnidadValor = detallePedidoDto.ArticuloDTO.UnidadValor,
                         TipoArticulo = new TipoArticulo
                         {
                             Id = detallePedidoDto.ArticuloDTO.TipoArticuloDTO.Id,
                             Nombre = detallePedidoDto.ArticuloDTO.TipoArticuloDTO.Nombre,
                             Descripcion = detallePedidoDto.ArticuloDTO.TipoArticuloDTO.Descripcion,
                         },
                         FechaActualizacion = detallePedidoDto.ArticuloDTO.FechaActualizacion,
                     },
                     Cantidad = detallePedidoDto.Cantidad,
                     ImpuestoValor = detallePedidoDto.ImpuestoValor,
                     ValorCompra = detallePedidoDto.ValorCompra,
                     ValorTotal = detallePedidoDto.ValorTotal,

                 };
             }*/
            public UsuarioDTO MapeoUsuarioTbAUsuarioDto(TbSisUsuario usuarioTb)
            {
                var usuarioDto = new UsuarioDTO
                {
                    Id = usuarioTb.Id,
                    Apellidos = usuarioTb.IdPersonaNavigation.Apellidos,
                    Nombres = usuarioTb.IdPersonaNavigation.Nombres,
                    Identificacion = usuarioTb.IdPersonaNavigation.Identificacion,
                    NombreUsuario = usuarioTb.NombreUsuario,
                    IdPersona = usuarioTb.IdPersona,
                    Mail = usuarioTb.IdPersonaNavigation.Mail,
                    Estado = usuarioTb.Estado,
                    DireccionDto = new DireccionDTO
                    {
                        Id = usuarioTb.IdPersonaNavigation.TbGrlDireccione.Id,
                        IdPersona = usuarioTb.IdPersona,
                        Ciudad = new CiudadDTO
                        {
                            Id = usuarioTb.IdPersonaNavigation.TbGrlDireccione.IdCiudadNavigation.Id,
                            Nombre = usuarioTb.IdPersonaNavigation.TbGrlDireccione.IdCiudadNavigation.Nombre,
                        },
                        IdCiudad = usuarioTb.IdPersonaNavigation.TbGrlDireccione.IdCiudad,
                        Descripcion = usuarioTb.IdPersonaNavigation.TbGrlDireccione.Descripcion,
                        EstadoVisual = usuarioTb.IdPersonaNavigation.TbGrlDireccione.EstadoVisual,
                    },
                    EstadoVisual = true,
                    Rol = new RolDTO
                    {
                        Id = usuarioTb.IdRol,
                        Nombre = usuarioTb.IdRolNavigation.Nombre,
                    },
                    Password = usuarioTb.Password,
                    TipoIdentificacionDTO = new TipoIdentificacionDTO
                    {
                        Id = usuarioTb.IdPersonaNavigation.IdTipoIdentificacionNavigation.Id,
                        Nombre = usuarioTb.IdPersonaNavigation.IdTipoIdentificacionNavigation.Nombre,
                    }
                };

                return usuarioDto;
            }

            public List<UsuarioDTO> MapeoArrayUsuarioTbAUsuarioDto(IEnumerable<TbSisUsuario> usuariosListTb)
            {
                return usuariosListTb.Select(u => this.MapeoUsuarioTbAUsuarioDto(u)).ToList();
            }

            public TbSisUsuario MapeoUsuarioCreacionDtoATbUsuario(UsuarioCreacionDTO usuarioCreacionDto)
            {
                return new TbSisUsuario
                {
                    IdPersona = usuarioCreacionDto.IdPersona,
                    NombreUsuario = usuarioCreacionDto.NombreUsuario,
                    Estado = usuarioCreacionDto.Estado,

                    IdPersonaNavigation = new TbGrlPersona
                    {
                        Apellidos = usuarioCreacionDto.Apellidos,
                        Nombres = usuarioCreacionDto.Nombres,
                        Identificacion = usuarioCreacionDto.Identificacion,
                        FechaCreacion = FechaGrl,
                        Mail = usuarioCreacionDto.Mail,
                        TbGrlDireccione = new TbGrlDirecciones
                        {

                            IdCiudad = usuarioCreacionDto.DireccionCreacionDTO.IdCiudad,
                            EstadoVisual = true,
                            Descripcion = usuarioCreacionDto.DireccionCreacionDTO.Descripcion,
                        },
                        IdTipoIdentificacion = usuarioCreacionDto.IdTipoIdentificacion,

                    },
                    Password = usuarioCreacionDto.Password,
                    IdRol = usuarioCreacionDto.IdRol,
                };
            }

            public void MapeoUsuarioEdicionDtoATbUsuario(UsuarioEditarDTO usuarioEditarDTO, TbSisUsuario usuarioTb)
            {
                usuarioTb.NombreUsuario = usuarioEditarDTO.NombreUsuario;
                usuarioTb.Estado = usuarioEditarDTO.Estado;
                usuarioTb.IdPersona = usuarioEditarDTO.IdPersona;

                // ⚡️ actualizar sobre la entidad ya existente
                if (usuarioTb.IdPersonaNavigation != null)
                {
                    usuarioTb.IdPersonaNavigation.Apellidos = usuarioEditarDTO.Apellidos;
                    usuarioTb.IdPersonaNavigation.Nombres = usuarioEditarDTO.Nombres;
                    usuarioTb.IdPersonaNavigation.Identificacion = usuarioEditarDTO.Identificacion;
                    usuarioTb.IdPersonaNavigation.Mail = usuarioEditarDTO.Mail;
                    usuarioTb.IdPersonaNavigation.FechaModificacion = FechaGrl;
                    usuarioTb.IdPersonaNavigation.IdTipoIdentificacion = usuarioEditarDTO.IdTipoIdentificacion;

                    // actualizar dirección
                    if (usuarioTb.IdPersonaNavigation.TbGrlDireccione != null)
                    {
                        usuarioTb.IdPersonaNavigation.TbGrlDireccione.IdCiudad = usuarioEditarDTO.DireccionEdicionDto.IdCiudad;
                        usuarioTb.IdPersonaNavigation.TbGrlDireccione.EstadoVisual = true;
                        usuarioTb.IdPersonaNavigation.TbGrlDireccione.Descripcion = usuarioEditarDTO.DireccionEdicionDto.Descripcion;
                    }
                }

                usuarioTb.Password = usuarioEditarDTO.Password;
                usuarioTb.IdRol = usuarioEditarDTO.IdRol;
            }

            public TbVenDetalleVenta MapeoDetalleVentaCreacionDtoADetalleVenta(DetalleVentaCreacionDTO detalleVentaCreacionDto)
            {
                return new TbVenDetalleVenta
                {
                    IdArticulo = detalleVentaCreacionDto.IdArticulo,
                    Cantidad = detalleVentaCreacionDto.Cantidad,
                    Descripcion = detalleVentaCreacionDto.Descripcion,
                    ValorCompra = detalleVentaCreacionDto.ValorCompra,
                    IdVenta = detalleVentaCreacionDto.IdVenta,
                };
            }

            public TbVenta MapeoVentaAVentaCreacion(VentaCreacionDTO ventaCreacionDto)
            {
                throw new NotImplementedException();
            }

            /*
             public TbVenDetalleVenta MapeoDetalleVentaCreacionDtoADetalleVenta(DetalleVentaCreacionDTO detalleVentaCreacionDto) {
                 return new TbVenDetalleVenta
                 {
                     IdArticulo = detalleVentaCreacionDto.ArticuloId,
                     Cantidad = detalleVentaCreacionDto.Cantidad,
                     Descripcion = detalleVentaCreacionDto.Descripcion,
                     ImpuestoValor = detalleVentaCreacionDto.ImpuestoValor,
                     ValorCompra = detalleVentaCreacionDto.ValorCompra,
                     ValorTotal = detalleVentaCreacionDto.ValorTotal,
                     IdVenta = detalleVentaCreacionDto.IdVenta,
                     //IdArticuloNavigation = new TbComArticulo
                     //{
                     //    Id = detalleVentaCreacionDto.ArticuloDetalleDto.Id,
                     //    Codigo = detalleVentaCreacionDto.ArticuloDetalleDto.Codigo,
                     //    IdImpuestoNavigation = new Tbcom
                     //    {
                     //        Id = detalleVentaCreacionDto.ArticuloDetalleDto.ImpuestoArticuloDto.Id,
                     //        ValorImpuesto = detalleVentaCreacionDto.ArticuloDetalleDto.ImpuestoArticuloDto.ValorImpuesto,
                     //        Nombre = detalleVentaCreacionDto.ArticuloDetalleDto.ImpuestoArticuloDto.Nombre
                     //    },
                     //    Unidad = detalleVentaCreacionDto.ArticuloDetalleDto.Unidad,
                     //    Nombre = detalleVentaCreacionDto.ArticuloDetalleDto.Nombre,

                     //}
                 };
             }
             public Venta MapeoVentaAVentaCreacion(VentaCreacionDTO ventaCreacionDto) {
                 return new Venta
                 {
                     IdCliente = ventaCreacionDto.IdCliente,
                     Documento = ventaCreacionDto.Documento,
                     IdEstado = ventaCreacionDto.IdEstado,
                     EstadoVisual = ventaCreacionDto.EstadoVisual,
                     SubTotal = ventaCreacionDto.SubTotal,
                     Total = ventaCreacionDto.Total,
                     UsuarioCreadorId = ventaCreacionDto.UsuarioCreadorId,
                     DetalleVenta = ventaCreacionDto.DetalleVenta.Select(this.MapeoDetalleVentaCreacionDtoADetalleVenta).ToList(),
                     FechaCreacion = DateTime.Now,
                     FechaVenta = DateTime.Now,
                     ValorIva = ventaCreacionDto.ValorIva,
                 };
             }*/
            public TbCompra MapeoCompraCreacionDtoACompraTb(CompraCreacionDTO compraCreacionDto)
            {
                return new TbCompra
                {
                    IdProveedor = compraCreacionDto.IdProveedor,
                    Documento = compraCreacionDto.Documento,
                    IdTransaccion = compraCreacionDto.IdTransaccion,
                    IdEstadoCompra = compraCreacionDto.IdEstado,
                    EstadoVisual = true,
                    IdUsuarioCreador = compraCreacionDto.IdUsuarioCreador,
                    TbComDetallesCompras = compraCreacionDto.DetalleComprasCreacionDto.Select(this.MapeoDetalleCompraCreacionDtoADetalleCompraDto).ToList(),
                    FechaCreacion = FechaGrl,
                    FechaCompra = compraCreacionDto.FechaCompra,
                };
            }

            public TbComDetallesCompra MapeoDetalleCompraCreacionDtoADetalleCompraDto(DetalleCompraCreacionDTO detalleComraCreacionDto)
            {
                return new TbComDetallesCompra
                {
                    IdArticulo = detalleComraCreacionDto.IdArticulo,
                    Cantidad = detalleComraCreacionDto.Cantidad,
                    Descripcion = detalleComraCreacionDto.Descripcion,
                    Codigo = detalleComraCreacionDto.Codigo,
                    FechaExpiracion = detalleComraCreacionDto.FechaExpiracion,
                    NumeroLote = detalleComraCreacionDto.NumeroLote,
                    ValorCompra = detalleComraCreacionDto.ValorCompra,
                    ValorVenta = detalleComraCreacionDto.ValorVenta,
                    ValorTotal = detalleComraCreacionDto.ValorTotal,
                    TbComImpuestoDetalles = detalleComraCreacionDto.Impuestos.Select(this.MapeoDetalleImpuestoCreacionDtoADetalleImpuestoDto).ToList(),
                };
            }

        public TbComImpuestoDetalle MapeoDetalleImpuestoCreacionDtoADetalleImpuestoDto(DetalleImpuestoCreacionDTO detalleImpuestoCreacionDto)
        {
            return new TbComImpuestoDetalle
            {
                IdTipoCalculo = detalleImpuestoCreacionDto.IdTipoCalculo,
                Nombre = detalleImpuestoCreacionDto.Nombre,
                Valor = detalleImpuestoCreacionDto.Valor,
            };
        }

        public TbVenta MapeoVentaCreacionDtoAVentaTb(VentaCreacionDTO ventaCreacionDto)
            {
                return new TbVenta
                {
                    IdCliente = ventaCreacionDto.IdCliente,
                    IdEstadoVenta = ventaCreacionDto.IdEstado,
                    EstadoVisual = true,
                    IdUsuarioCreador = ventaCreacionDto.UsuarioCreadorId,
                    TbVenDetalleVenta = ventaCreacionDto.DetalleVentaCreacionDto.Select(this.MapeoDetalleVentaCreacionDtoADetalleVentaDto).ToList(),
                    FechaCreacion = FechaGrl,
                    FechaVenta = ventaCreacionDto.FechaCompra,
                };
            }

            public TbVenDetalleVenta MapeoDetalleVentaCreacionDtoADetalleVentaDto(DetalleVentaCreacionDTO detalleVentaCreacionDto)
            {
                return new TbVenDetalleVenta
                {
                    IdArticulo = detalleVentaCreacionDto.IdArticulo,
                    Cantidad = detalleVentaCreacionDto.Cantidad,
                    Descripcion = detalleVentaCreacionDto.Descripcion,
                    ValorCompra = detalleVentaCreacionDto.ValorCompra,
                    ValorVenta = detalleVentaCreacionDto.ValorVenta,
                };
            }
            public TbComProveedores MapeoProveedorDtoAProveedorTb(ProveedorCreacionDTO provedorCreacion)
            {
                return new TbComProveedores
                {

                    Descripcion = provedorCreacion.Descripcion,
                    Estado = true,
                    EstadoVisual = true,
                    IdPersonaNavigation = new TbGrlPersona
                    {
                        Apellidos = provedorCreacion.Apellidos,
                        Nombres = provedorCreacion.Nombres,
                        Identificacion = provedorCreacion.Identificacion,
                        FechaCreacion = FechaGrl,
                        Mail = provedorCreacion.Mail,
                        TbGrlDireccione = new TbGrlDirecciones
                        {
                            IdCiudad = provedorCreacion.DireccionCreacionDto.IdCiudad,
                            EstadoVisual = true,
                            Descripcion = provedorCreacion.DireccionCreacionDto.Descripcion,
                        },
                        IdTipoIdentificacion = provedorCreacion.IdIdentificacion,
                    },
                    RazonSocial = provedorCreacion.RazonSocial,
                };
            }

            public TbComCliente MapeoCLienteDtoAClienteTb(ClienteCreacionDTO clienteCreacion)
            {
                return new TbComCliente
                {

                    Estado = true,
                    EstadoVisual = true,
                    IdPersonaNavigation = new TbGrlPersona
                    {
                        Apellidos = clienteCreacion.Apellidos,
                        Nombres = clienteCreacion.Nombres,
                        Identificacion = clienteCreacion.Identificacion,
                        FechaCreacion = FechaGrl,
                        Mail = clienteCreacion.Mail,
                        Telefono = clienteCreacion.Telefono,
                        TbGrlDireccione = new TbGrlDirecciones
                        {
                            IdCiudad = clienteCreacion.DireccionCreacionDto.IdCiudad,
                            EstadoVisual = true,
                            Descripcion = clienteCreacion.DireccionCreacionDto.Descripcion,
                        },
                        IdTipoIdentificacion = clienteCreacion.IdTipoIdentificacion,
                    },
                };
            }

            public TbComCliente MapeoCLienteEditarDtoAClienteTb(ClienteCreacionDTO clienteCreacion)
            {
                return new TbComCliente
                {

                    Estado = true,
                    EstadoVisual = true,
                    IdPersonaNavigation = new TbGrlPersona
                    {
                        Apellidos = clienteCreacion.Apellidos,
                        Nombres = clienteCreacion.Nombres,
                        Identificacion = clienteCreacion.Identificacion,
                        FechaCreacion = FechaGrl,
                        Mail = clienteCreacion.Mail,
                        Telefono = clienteCreacion.Telefono,
                        TbGrlDireccione = new TbGrlDirecciones
                        {
                            IdCiudad = clienteCreacion.DireccionCreacionDto.IdCiudad,
                            EstadoVisual = true,
                            Descripcion = clienteCreacion.DireccionCreacionDto.Descripcion,
                        },
                        IdTipoIdentificacion = clienteCreacion.IdTipoIdentificacion,
                    },
                };
            }

            public ProveedorDTO MapeoProveedorTbAProveedorDto(TbComProveedores provedorTb)
            {
                return new ProveedorDTO
                {
                    Descripcion = provedorTb.Descripcion,
                    EstadoVisual = true,
                    Nombres = provedorTb.IdPersonaNavigation.Nombres,
                    Apellidos = provedorTb.IdPersonaNavigation.Apellidos,
                    Identificacion = provedorTb.IdPersonaNavigation.Identificacion,
                    TipoIdentificacionDto = new TipoIdentificacionDTO
                    {
                        Id = provedorTb.IdPersonaNavigation.IdTipoIdentificacionNavigation.Id,
                        Nombre = provedorTb.IdPersonaNavigation.IdTipoIdentificacionNavigation.Nombre,
                    },
                    Mail = provedorTb.IdPersonaNavigation.Mail,
                    Telefono = provedorTb.IdPersonaNavigation.TbGrlDireccione.Descripcion,
                    RazonSocial = provedorTb.RazonSocial,
                    Estado = provedorTb.Estado,
                    DireccionDto = new DireccionDTO
                    {
                        Id = provedorTb.IdPersonaNavigation.TbGrlDireccione.Id,
                        Descripcion = provedorTb.IdPersonaNavigation.TbGrlDireccione.Descripcion,
                        IdCiudad = provedorTb.IdPersonaNavigation.TbGrlDireccione.IdCiudad,
                        Ciudad = new CiudadDTO
                        {
                            Id = provedorTb.IdPersonaNavigation.TbGrlDireccione.IdCiudadNavigation.Id,
                            Nombre = provedorTb.IdPersonaNavigation.TbGrlDireccione.IdCiudadNavigation.Nombre,
                        },
                    },
                    Id = provedorTb.Id,
                    FechaCreacion = provedorTb.IdPersonaNavigation.FechaCreacion,
                    FechaModificacion = provedorTb.IdPersonaNavigation.FechaModificacion,

                };
            }

            public List<ProveedorDTO> MapeoProveedorTbListaAProveedorDtoLista(List<TbComProveedores> listProvedorTb)
            {
                return listProvedorTb.Select(this.MapeoProveedorTbAProveedorDto).ToList();
            }

            public ClienteDTO MapeoClienteTbAClienteDto(TbComCliente clienteTb)
            {
                return new ClienteDTO
                {
                    EstadoVisual = true,
                    Nombres = clienteTb.IdPersonaNavigation.Nombres,
                    Apellidos = clienteTb.IdPersonaNavigation.Apellidos,
                    TipoIdentificacionDto = new TipoIdentificacionDTO
                    {
                        Id = clienteTb.IdPersonaNavigation.IdTipoIdentificacionNavigation.Id,
                        Nombre = clienteTb.IdPersonaNavigation.IdTipoIdentificacionNavigation.Nombre,
                    },
                    Identificacion = clienteTb.IdPersonaNavigation.Identificacion,
                    Mail = clienteTb.IdPersonaNavigation.Mail,
                    Telefono = clienteTb.IdPersonaNavigation.Telefono,
                    DireccionDto = new DireccionDTO
                    {
                        Id = clienteTb.IdPersonaNavigation.TbGrlDireccione.Id,
                        Descripcion = clienteTb.IdPersonaNavigation.TbGrlDireccione.Descripcion,
                        IdCiudad = clienteTb.IdPersonaNavigation.TbGrlDireccione.IdCiudad,
                        Ciudad = new CiudadDTO
                        {
                            Id = clienteTb.IdPersonaNavigation.TbGrlDireccione.IdCiudadNavigation.Id,
                            Nombre = clienteTb.IdPersonaNavigation.TbGrlDireccione.IdCiudadNavigation.Nombre,
                        },
                    },
                    Id = clienteTb.Id,
                    Estado = clienteTb.Estado
                };
            }

            public void MapeoProveedorEditarDtoAProveedorTb(ProveedorEditarDTO provedorEditar, TbComProveedores proveedoresTb)
            {
                proveedoresTb.Estado = provedorEditar.Estado;
                proveedoresTb.RazonSocial = provedorEditar.RazonSocial;
                proveedoresTb.Descripcion = provedorEditar.Descripcion;
                // ⚡️ actualizar sobre la entidad ya existente
                if (proveedoresTb.IdPersonaNavigation != null)
                {
                    proveedoresTb.IdPersonaNavigation.Apellidos = provedorEditar.Apellidos;
                    proveedoresTb.IdPersonaNavigation.Nombres = provedorEditar.Nombres;
                    proveedoresTb.IdPersonaNavigation.Identificacion = provedorEditar.Identificacion;
                    proveedoresTb.IdPersonaNavigation.Mail = provedorEditar.Mail;
                    proveedoresTb.IdPersonaNavigation.FechaModificacion = FechaGrl;
                    proveedoresTb.IdPersonaNavigation.IdTipoIdentificacion = provedorEditar.IdIdentificacion;
                    // actualizar dirección
                    if (proveedoresTb.IdPersonaNavigation.TbGrlDireccione != null)
                    {
                        proveedoresTb.IdPersonaNavigation.TbGrlDireccione.IdCiudad = provedorEditar.DireccionEdicionDto.IdCiudad;
                        proveedoresTb.IdPersonaNavigation.TbGrlDireccione.EstadoVisual = true;
                        proveedoresTb.IdPersonaNavigation.TbGrlDireccione.Descripcion = provedorEditar.DireccionEdicionDto.Descripcion;
                    }
                }
            }

            public void MapeoCompraEdicionDtoACompraTb(CompraEditarDTO compraEditarDto, TbCompra compraTb)
            {
                compraTb.FechaModificacion = FechaGrl;
                compraTb.IdEstadoCompra = compraEditarDto.IdEstado;
                compraTb.Documento = compraEditarDto.Documento;

            }

            public void MapeoVentaEdicionDtoAVentaTb(VentaEditarDTO ventaEditarDto, TbVenta ventaTb)
            {
                ventaTb.FechaModificacion = FechaGrl;
                ventaTb.IdEstadoVenta = ventaEditarDto.IdEstado;
                ventaTb.Documento = ventaEditarDto.Documento;
                ventaTb.FechaModificacion = FechaGrl;

            }
            public List<VentaMinDTO> MapeoListaVentasTbAListaVentasDto(List<TbVenta> listaResultado)
            {
                return listaResultado.Select(this.MapeoVentaTbAVentaDto).ToList();
            }

            public VentaMinDTO MapeoVentaTbAVentaDto(TbVenta ventaTb)
            {

                var venta = new VentaMinDTO
                {
                    Id = ventaTb.Id,
                    UsuarioMinDTO = new UsuarioMinDTO
                    {
                        Id = ventaTb.IdUsuarioCreadorNavigation.Id,
                        Apellidos = ventaTb.IdUsuarioCreadorNavigation.IdPersonaNavigation.Apellidos,
                        Nombres = ventaTb.IdUsuarioCreadorNavigation.IdPersonaNavigation.Nombres,
                    },
                    ClienteMinDTO = new ClienteMinDTO
                    {
                        Id = ventaTb.IdClienteNavigation.Id,
                        Nombres = ventaTb.IdClienteNavigation.IdPersonaNavigation.Nombres,
                        Identificacion = ventaTb.IdClienteNavigation.IdPersonaNavigation.Identificacion,
                        Mail = ventaTb.IdClienteNavigation.IdPersonaNavigation.Mail,
                    },
                    Documento = ventaTb.Documento,
                    FechaVenta = ventaTb.FechaVenta,
                    EstadoVentaDTO = new EstadoVentaDTO
                    {
                        Id = ventaTb.IdEstadoVentaNavigation.Id,
                        Nombre = ventaTb.IdEstadoVentaNavigation.Nombre,
                    },

                };
                return venta;
            }
            public List<CompraMinDTO> MapeoListaCompraTbAListaCompraDto(List<TbCompra> listaResultado)
            {
                return listaResultado.Select(this.MapeoCompraTbACompraDto).ToList();
            }

            public CompraMinDTO MapeoCompraTbACompraDto(TbCompra compraTb)
            {

                var compra = new CompraMinDTO
                {
                    Id = compraTb.Id,
                    IdProveedor = compraTb.IdProveedor,
                    UsuarioCreadorMinDTO = new UsuarioMinDTO
                    {
                        Id = compraTb.IdUsuarioCreadorNavigation.Id,
                        Apellidos = compraTb.IdUsuarioCreadorNavigation.IdPersonaNavigation.Apellidos,
                        Nombres = compraTb.IdUsuarioCreadorNavigation.IdPersonaNavigation.Nombres,
                    },
                    ProveedorMinDto = new ProveedorMinDTO
                    {
                        Id = compraTb.IdProveedorNavigation.Id,
                        RazonSocial = compraTb.IdProveedorNavigation.RazonSocial,
                        Descripcion = compraTb.IdProveedorNavigation.Descripcion,
                        Identificacion = compraTb.IdProveedorNavigation.IdPersonaNavigation.Identificacion,
                        Mail = compraTb.IdProveedorNavigation.IdPersonaNavigation.Mail,
                    },
                    Documento = compraTb.Documento,
                    FechaCompra = compraTb.FechaCompra,
                    IdEstado = compraTb.IdEstadoCompra,
                    EstadoCompra = new EstadoCompraDTO
                    {
                        Id = compraTb.IdEstadoCompraNavigation.Id,
                        Nombre = compraTb.IdEstadoCompraNavigation.Nombre,
                    },

                };

                return compra;
            }

            public CompraDTO MapeoCompraTbACompraCompletaDto (TbCompra compraTb)
            {
                DateOnly fechaSolo = DateOnly.FromDateTime(DateTime.Now);
                var compra = new CompraDTO
                {
                    Id = compraTb.Id,
                    IdProveedor = compraTb.IdProveedor,
                    UsuarioCreador = new UsuarioDTO
                    {
                        Id = compraTb.IdUsuarioCreadorNavigation.Id,
                        Apellidos = compraTb.IdUsuarioCreadorNavigation.IdPersonaNavigation.Apellidos,
                        Nombres = compraTb.IdUsuarioCreadorNavigation.IdPersonaNavigation.Nombres,
                        Identificacion = compraTb.IdUsuarioCreadorNavigation.IdPersonaNavigation.Identificacion,
                        Mail = compraTb.IdUsuarioCreadorNavigation.IdPersonaNavigation.Mail,
                    },
                    ProveedorDto = new ProveedorDTO
                    {
                        Id = compraTb.IdProveedorNavigation.Id,
                        RazonSocial = compraTb.IdProveedorNavigation.RazonSocial,
                        Descripcion = compraTb.IdProveedorNavigation.Descripcion,
                        Identificacion = compraTb.IdProveedorNavigation.IdPersonaNavigation.Identificacion,
                        DireccionDto = new DireccionDTO
                        {
                            Descripcion = compraTb.IdProveedorNavigation.IdPersonaNavigation.TbGrlDireccione.Descripcion,
                            Ciudad = new CiudadDTO
                            {
                                Id = compraTb.IdProveedorNavigation.IdPersonaNavigation.TbGrlDireccione.IdCiudadNavigation.Id,
                                Nombre = compraTb.IdProveedorNavigation.IdPersonaNavigation.TbGrlDireccione.IdCiudadNavigation.Nombre,
                            },
                        },
                    },
                    Documento = compraTb.Documento,
                    FechaCompra = compraTb.FechaCompra,
                    FechaCreacion = compraTb.FechaCreacion,
                    FechaModificacion = compraTb.FechaModificacion?? compraTb.FechaCompra,
                    IdEstado = compraTb.IdEstadoCompra,
                    EstadoCompra = new EstadoCompraDTO
                    {
                        Id = compraTb.IdEstadoCompraNavigation.Id,
                        Nombre = compraTb.IdEstadoCompraNavigation.Nombre,
                    },
                    DetalleCompras = compraTb.TbComDetallesCompras.Select(d => new DetalleCompraDTO
                    {
                        Id = d.Id,
                        ArticuloDTO = new ArticuloDTO
                        {
                            Id = d.IdArticuloNavigation.Id,
                            Descripcion = d.IdArticuloNavigation.Descripcion,
                            Nombre = d.IdArticuloNavigation.Nombre,
                            UnidadMedidaDto = new UnidadMedidaDTO
                            {
                                Id = d.IdArticuloNavigation.IdUnidadNavigation.Id,
                                Nombre = d.IdArticuloNavigation.IdUnidadNavigation.Nombre
                            },
                            UnidadValor = d.IdArticuloNavigation.UnidadValor,
                            FechaActualizacion = d.IdArticuloNavigation.FechaActualizacion?? d.IdArticuloNavigation.FechaCreacion,
                            FechaCreacion = d.IdArticuloNavigation.FechaCreacion,
                            TipoArticuloDTO = new TipoArticuloDTO
                            {
                                Id = d.IdArticuloNavigation.IdTipoArticuloNavigation.Id,
                                Nombre = d.IdArticuloNavigation.IdTipoArticuloNavigation.Nombre,
                                Descripcion = d.IdArticuloNavigation.IdTipoArticuloNavigation.Descripcion,
                            },
                            MarcaDTO = new MarcaDTO
                            {
                                Id = d.IdArticuloNavigation.IdMarcaNavigation.Id,
                                Nombre = d.IdArticuloNavigation.IdMarcaNavigation.Nombre,
                                Descripcion = d.IdArticuloNavigation.IdMarcaNavigation.Descripcion,
                            },
                        },
                        Codigo = d.Codigo,
                        Lote = d.NumeroLote,
                        FechaCaducidad = d.FechaExpiracion?.ToDateTime(TimeOnly.MinValue),
                        Cantidad = d.Cantidad,
                        Descripcion = d.Descripcion,
                        ValorCompra = d.ValorCompra,
                        ValorVenta = d.ValorVenta,
                        ValorTotal = d.ValorTotal,
                        Impuestos = d.TbComImpuestoDetalles.Select(i => new DetalleImpuestoDTO
                        {
                            Id = i.Id,
                            IdDetalleCompra = i.IdDetalleCompra,
                            IdImpuesto = 0,
                            Nombre = i.Nombre,
                            Valor = i.Valor,
                            IdTipoCalculo = i.IdTipoCalculo,
                        }).ToList(),
                    }).ToList(),

                };
                return compra;
            }

            public VentaDTO MapeoVentaTbAVentaCompletaDto(TbVenta ventaTb)
            {

                var venta = new VentaDTO
                {
                    Id = ventaTb.Id,
                    IdCliente = ventaTb.IdCliente,
                    UsuarioCreador = new UsuarioDTO
                    {
                        Id = ventaTb.IdUsuarioCreadorNavigation.Id,
                        Apellidos = ventaTb.IdUsuarioCreadorNavigation.IdPersonaNavigation.Apellidos,
                        Nombres = ventaTb.IdUsuarioCreadorNavigation.IdPersonaNavigation.Nombres,
                        Identificacion = ventaTb.IdUsuarioCreadorNavigation.IdPersonaNavigation.Identificacion,
                        Mail = ventaTb.IdUsuarioCreadorNavigation.IdPersonaNavigation.Mail,
                    },
                    Cliente = new ClienteDTO
                    {
                        Id = ventaTb.IdClienteNavigation.Id,
                        Nombres = ventaTb.IdClienteNavigation.IdPersonaNavigation.Nombres,
                        Identificacion = ventaTb.IdClienteNavigation.IdPersonaNavigation.Identificacion,
                        DireccionDto = new DireccionDTO
                        {
                            Id = ventaTb.IdClienteNavigation.IdPersonaNavigation.TbGrlDireccione.Id,
                            Descripcion = ventaTb.IdClienteNavigation.IdPersonaNavigation.TbGrlDireccione.Descripcion,
                            Ciudad = new CiudadDTO
                            {
                                Id = ventaTb.IdClienteNavigation.IdPersonaNavigation.TbGrlDireccione.IdCiudadNavigation.Id,
                                Nombre = ventaTb.IdClienteNavigation.IdPersonaNavigation.TbGrlDireccione.IdCiudadNavigation.Nombre
                            },
                        },
                    },
                    Documento = ventaTb.Documento,
                    FechaVenta = ventaTb.FechaVenta,
                    FechaCreacion = ventaTb.FechaCreacion,
                    FechaModificacion = ventaTb.FechaModificacion ?? DateTime.Now,
                    IdEstado = ventaTb.IdEstadoVenta,
                    EstadoVenta = new EstadoVentaDTO
                    {
                        Id = ventaTb.IdEstadoVentaNavigation.Id,
                        Nombre = ventaTb.IdEstadoVentaNavigation.Nombre,
                    },
                    DetalleVenta = ventaTb.TbVenDetalleVenta.Select(d => new DetalleVentaDTO
                    {
                        Id = d.Id,
                        Articulo = new ArticuloDTO
                        {
                            Id = d.IdArticuloNavigation.Id,
                            Descripcion = d.IdArticuloNavigation.Descripcion,
                            Nombre = d.IdArticuloNavigation.Nombre,
                            UnidadMedidaDto = new UnidadMedidaDTO
                            {
                                Id = d.IdArticuloNavigation.IdUnidadNavigation.Id,
                                Nombre = d.IdArticuloNavigation.IdUnidadNavigation.Nombre
                            },
                            UnidadValor = d.IdArticuloNavigation.UnidadValor,
                            FechaActualizacion = d.IdArticuloNavigation.FechaActualizacion ?? DateTime.Now,
                            FechaCreacion = d.IdArticuloNavigation.FechaCreacion,
                            FechaCaducidad = d.IdArticuloNavigation.FechaCaducidad ?? DateTime.Now,
                            TipoArticuloDTO = new TipoArticuloDTO
                            {
                                Id = d.IdArticuloNavigation.IdTipoArticuloNavigation.Id,
                                Nombre = d.IdArticuloNavigation.IdTipoArticuloNavigation.Nombre,
                                Descripcion = d.IdArticuloNavigation.IdTipoArticuloNavigation.Descripcion,
                            },
                            MarcaDTO = new MarcaDTO
                            {
                                Id = d.IdArticuloNavigation.IdMarcaNavigation.Id,
                                Nombre = d.IdArticuloNavigation.IdMarcaNavigation.Nombre,
                                Descripcion = d.IdArticuloNavigation.IdMarcaNavigation.Descripcion,
                            }
                        },
                        Cantidad = d.Cantidad,
                        Descripcion = d.Descripcion,
                        ValorCompra = d.ValorCompra,
                        ValorVenta = d.ValorVenta,
                    }).ToList(),

                };
                return venta;
            }

            public PermisosRolDTO MapeoTbSisPermisorRolAPermisosRolDTO(TbSisPermisosRol permisosRolTb)
            {
                return new PermisosRolDTO
                {
                    Id = permisosRolTb.Id,
                    IdMenu = permisosRolTb.IdMenu,
                    IdRol = permisosRolTb.IdRol,
                    Menu = new MenuDTO
                    {
                        Id = permisosRolTb.IdMenuNavigation.Id,
                        Nombre = permisosRolTb.IdMenuNavigation.Nombre,
                    },
                };
            }
            public List<PermisosRolDTO> MapeoListaTbSisPermisosRolAPermisosRolDTO(IEnumerable<TbSisPermisosRol> listaPermisosRolTb)
            {
                return listaPermisosRolTb.Select(this.MapeoTbSisPermisorRolAPermisosRolDTO).ToList();
            }
        }
    }