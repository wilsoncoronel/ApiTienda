using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;

using SistemaTienda.Model;
namespace SistemaTienda.DAL.DBContext;

public partial class TiendaDbContext : DbContext
{
    public TiendaDbContext()
    {
    }

    public TiendaDbContext(DbContextOptions<TiendaDbContext> options)
        : base(options)
    {
    }

    public virtual DbSet<TbComArticulo> TbComArticulos { get; set; }

    public virtual DbSet<TbComArticulosImpuesto> TbComArticulosImpuestos { get; set; }

    public virtual DbSet<TbComCliente> TbComClientes { get; set; }

    public virtual DbSet<TbComCreditoProveedor> TbComCreditoProveedors { get; set; }

    public virtual DbSet<TbComCreditoProveedorMovimiento> TbComCreditoProveedorMovimientos { get; set; }

    public virtual DbSet<TbComDetalleDevolucionCompra> TbComDetalleDevolucionCompras { get; set; }

    public virtual DbSet<TbComDetallesCompra> TbComDetallesCompras { get; set; }

    public virtual DbSet<TbComDevolucionCompra> TbComDevolucionCompras { get; set; }

    public virtual DbSet<TbComEstadosCompra> TbComEstadosCompras { get; set; }

    public virtual DbSet<TbComEstadosImpuesto> TbComEstadosImpuestos { get; set; }

    public virtual DbSet<TbComImpuesto> TbComImpuestos { get; set; }

    public virtual DbSet<TbComImpuestoDetalle> TbComImpuestoDetalles { get; set; }

    public virtual DbSet<TbComImpuestoDetalleDevolucionCompra> TbComImpuestoDetalleDevolucionCompras { get; set; }

    public virtual DbSet<TbComMarca> TbComMarcas { get; set; }

    public virtual DbSet<TbComPorcentajeGanancia> TbComPorcentajeGanancia { get; set; }

    public virtual DbSet<TbComProveedores> TbComProveedores { get; set; }

    public virtual DbSet<TbComTipoCalculoImpuesto> TbComTipoCalculoImpuestos { get; set; }

    public virtual DbSet<TbComTipoDevolucionCompra> TbComTipoDevolucionCompras { get; set; }

    public virtual DbSet<TbComTipoMovimientoCredito> TbComTipoMovimientoCreditos { get; set; }

    public virtual DbSet<TbComTiposArticulo> TbComTiposArticulos { get; set; }

    public virtual DbSet<TbComUnidadesMedida> TbComUnidadesMedida { get; set; }

    public virtual DbSet<TbCompra> TbCompras { get; set; }

    public virtual DbSet<TbContAsientoContable> TbContAsientoContables { get; set; }

    public virtual DbSet<TbContCuentaContable> TbContCuentaContables { get; set; }

    public virtual DbSet<TbContPartidaContable> TbContPartidaContables { get; set; }

    public virtual DbSet<TbGrlCiudades> TbGrlCiudades { get; set; }

    public virtual DbSet<TbGrlDirecciones> TbGrlDirecciones { get; set; }

    public virtual DbSet<TbGrlPersona> TbGrlPersonas { get; set; }

    public virtual DbSet<TbGrlTipoIdentificacion> TbGrlTipoIdentificacions { get; set; }

    public virtual DbSet<TbInvAjusteInventario> TbInvAjusteInventarios { get; set; }

    public virtual DbSet<TbInvAjusteLote> TbInvAjusteLotes { get; set; }

    public virtual DbSet<TbInvConsumoLote> TbInvConsumoLotes { get; set; }

    public virtual DbSet<TbInvDetalleAjusteInventario> TbInvDetalleAjusteInventarios { get; set; }

    public virtual DbSet<TbInvDevolucionLote> TbInvDevolucionLotes { get; set; }

    public virtual DbSet<TbInvEstadosAjuste> TbInvEstadosAjustes { get; set; }

    public virtual DbSet<TbInvImpuestosDetalleAjuste> TbInvImpuestosDetalleAjustes { get; set; }

    public virtual DbSet<TbInvLote> TbInvLotes { get; set; }

    public virtual DbSet<TbInvMovimiento> TbInvMovimientos { get; set; }

    public virtual DbSet<TbInvTransacciones> TbInvTransacciones { get; set; }

    public virtual DbSet<TbPedDetallesPedido> TbPedDetallesPedidos { get; set; }

    public virtual DbSet<TbPedEstadosPedido> TbPedEstadosPedidos { get; set; }

    public virtual DbSet<TbPedidos> TbPedidos { get; set; }

    public virtual DbSet<TbSisMenu> TbSisMenus { get; set; }

    public virtual DbSet<TbSisPermisosRol> TbSisPermisosRols { get; set; }

    public virtual DbSet<TbSisRol> TbSisRols { get; set; }

    public virtual DbSet<TbSisUsuario> TbSisUsuarios { get; set; }

    public virtual DbSet<TbVenDetalleDevolucionVenta> TbVenDetalleDevolucionVenta { get; set; }

    public virtual DbSet<TbVenDetallePago> TbVenDetallePagos { get; set; }

    public virtual DbSet<TbVenDetalleVenta> TbVenDetalleVenta { get; set; }

    public virtual DbSet<TbVenDevolucionVenta> TbVenDevolucionVenta { get; set; }

    public virtual DbSet<TbVenEstadosVenta> TbVenEstadosVentas { get; set; }

    public virtual DbSet<TbVenPagoVenta> TbVenPagoVenta { get; set; }

    public virtual DbSet<TbVenTipoPago> TbVenTipoPagos { get; set; }

    public virtual DbSet<TbVentEstadosPago> TbVentEstadosPagos { get; set; }

    public virtual DbSet<TbVenta> TbVentas { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
#warning To protect potentially sensitive information in your connection string, you should move it out of source code. You can avoid scaffolding the connection string by using the Name= syntax to read it from configuration - see https://go.microsoft.com/fwlink/?linkid=2131148. For more guidance on storing connection strings, see https://go.microsoft.com/fwlink/?LinkId=723263.
        => optionsBuilder.UseSqlServer("Server=DESKTOP-QO2URC6\\SQLEXPRESS;Database=TiendaDb;User Id=sa;Password=wili199308; TrustServerCertificate=True;");

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<TbComArticulo>(entity =>
        {
            entity.Property(e => e.Descripcion).HasMaxLength(500);
            entity.Property(e => e.FechaActualizacion).HasColumnType("datetime");
            entity.Property(e => e.FechaCreacion).HasColumnType("datetime");
            entity.Property(e => e.Nombre).HasMaxLength(200);
            entity.Property(e => e.UnidadValor).HasColumnType("numeric(18, 4)");
            entity.Property(e => e.ValorCompra).HasColumnType("numeric(18, 4)");
            entity.Property(e => e.ValorVenta).HasColumnType("numeric(18, 4)");

            entity.HasOne(d => d.IdMarcaNavigation).WithMany(p => p.TbComArticulos)
                .HasForeignKey(d => d.IdMarca)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_TbComArticulos_TbComMarca");

            entity.HasOne(d => d.IdPorcentajeGananciaNavigation).WithMany(p => p.TbComArticulos)
                .HasForeignKey(d => d.IdPorcentajeGanancia)
                .HasConstraintName("FK_TbComArticulos_TbComPorcentajeGanancia");

            entity.HasOne(d => d.IdTipoArticuloNavigation).WithMany(p => p.TbComArticulos)
                .HasForeignKey(d => d.IdTipoArticulo)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_TbComArticulos_TbComTiposArticulos");

            entity.HasOne(d => d.IdUnidadNavigation).WithMany(p => p.TbComArticulos)
                .HasForeignKey(d => d.IdUnidad)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_TbComArticulos_TbComUnidadesMedida");

            entity.HasOne(d => d.IdUsuarioCreadorNavigation).WithMany(p => p.TbComArticulos)
                .HasForeignKey(d => d.IdUsuarioCreador)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_TbComArticulos_TbSisUsuarios");
        });

        modelBuilder.Entity<TbComArticulosImpuesto>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK_TbComImpuestosArticulos");

            entity.HasOne(d => d.IdArticuloNavigation).WithMany(p => p.TbComArticulosImpuestos)
                .HasForeignKey(d => d.IdArticulo)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_TbComArticulosImpuestos_TbComArticulos");

            entity.HasOne(d => d.IdImpuestoNavigation).WithMany(p => p.TbComArticulosImpuestos)
                .HasForeignKey(d => d.IdImpuesto)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_TbComArticulosImpuestos_TbComImpuestos");
        });

        modelBuilder.Entity<TbComCliente>(entity =>
        {
            entity.HasOne(d => d.IdPersonaNavigation).WithMany(p => p.TbComClientes)
                .HasForeignKey(d => d.IdPersona)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_TbComClientes_TbGrlPersonas");
        });

        modelBuilder.Entity<TbComCreditoProveedor>(entity =>
        {
            entity.ToTable("TbComCreditoProveedor");

            entity.HasIndex(e => e.IdDevolucionCompra, "UX_TbComCreditoProveedor_IdDevolucionCompra").IsUnique();

            entity.Property(e => e.FechaCreacion).HasColumnType("datetime");
            entity.Property(e => e.ValorDisponible).HasColumnType("numeric(18, 4)");
            entity.Property(e => e.ValorOriginal).HasColumnType("numeric(18, 4)");

            entity.HasOne(d => d.IdDevolucionCompraNavigation).WithOne(p => p.TbComCreditoProveedor)
                .HasForeignKey<TbComCreditoProveedor>(d => d.IdDevolucionCompra)
                .HasConstraintName("FK_TbComCreditoProveedor_TbComDevolucionCompra");
        });

        modelBuilder.Entity<TbComCreditoProveedorMovimiento>(entity =>
        {
            entity.ToTable("TbComCreditoProveedorMovimiento");

            entity.Property(e => e.FechaCreacion).HasColumnType("datetime");
            entity.Property(e => e.Observacion).HasMaxLength(200);
            entity.Property(e => e.Valor).HasColumnType("numeric(18, 4)");

            entity.HasOne(d => d.IdCompraNavigation).WithMany(p => p.TbComCreditoProveedorMovimientos)
                .HasForeignKey(d => d.IdCompra)
                .HasConstraintName("FK_TbComCreditoProveedorMovimiento_TbCompras");

            entity.HasOne(d => d.IdCreditoProveedorNavigation).WithMany(p => p.TbComCreditoProveedorMovimientos)
                .HasForeignKey(d => d.IdCreditoProveedor)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_TbComCreditoProveedorMovimiento_TbComCreditoProveedor");

            entity.HasOne(d => d.IdTipoMovimientoNavigation).WithMany(p => p.TbComCreditoProveedorMovimientos)
                .HasForeignKey(d => d.IdTipoMovimiento)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_TbComCreditoProveedorMovimiento_TbComTipoMovimientoCredito");
        });

        modelBuilder.Entity<TbComDetalleDevolucionCompra>(entity =>
        {
            entity.ToTable("TbComDetalleDevolucionCompra");

            entity.Property(e => e.Cantidad).HasColumnType("numeric(18, 4)");
            entity.Property(e => e.Valor).HasColumnType("numeric(18, 4)");

            entity.HasOne(d => d.IdArticuloNavigation).WithMany(p => p.TbComDetalleDevolucionCompras)
                .HasForeignKey(d => d.IdArticulo)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_TbComDetalleDevolucionCompra_TbComArticulos");

            entity.HasOne(d => d.IdDevolucionCompraNavigation).WithMany(p => p.TbComDetalleDevolucionCompras)
                .HasForeignKey(d => d.IdDevolucionCompra)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_TbComDetalleDevolucionCompra_TbComDevolucionCompra");
        });

        modelBuilder.Entity<TbComDetallesCompra>(entity =>
        {
            entity.Property(e => e.Cantidad).HasColumnType("numeric(18, 4)");
            entity.Property(e => e.Codigo)
                .HasMaxLength(50)
                .IsFixedLength();
            entity.Property(e => e.Descripcion).HasMaxLength(500);
            entity.Property(e => e.NumeroLote)
                .HasMaxLength(50)
                .IsFixedLength();
            entity.Property(e => e.ValorCompra).HasColumnType("numeric(18, 4)");
            entity.Property(e => e.ValorTotal).HasColumnType("numeric(18, 4)");
            entity.Property(e => e.ValorVenta).HasColumnType("numeric(18, 4)");

            entity.HasOne(d => d.IdArticuloNavigation).WithMany(p => p.TbComDetallesCompras)
                .HasForeignKey(d => d.IdArticulo)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_TbComDetallesCompras_TbComArticulos");

            entity.HasOne(d => d.IdCompraNavigation).WithMany(p => p.TbComDetallesCompras)
                .HasForeignKey(d => d.IdCompra)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_TbComDetallesCompras_TbCompras");
        });

        modelBuilder.Entity<TbComDevolucionCompra>(entity =>
        {
            entity.ToTable("TbComDevolucionCompra");

            entity.Property(e => e.FechaCreacion).HasColumnType("datetime");
            entity.Property(e => e.FechaReversion).HasColumnType("datetime");
            entity.Property(e => e.Motivo)
                .HasMaxLength(200)
                .IsFixedLength();

            entity.HasOne(d => d.IdProveedorNavigation).WithMany(p => p.TbComDevolucionCompras)
                .HasForeignKey(d => d.IdProveedor)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_TbComDevolucionCompra_TbComProveedores");

            entity.HasOne(d => d.IdTipoDevolucionNavigation).WithMany(p => p.TbComDevolucionCompras)
                .HasForeignKey(d => d.IdTipoDevolucion)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_TbComDevolucionCompra_TbComTipoDevolucionCompra");

            entity.HasOne(d => d.IdUsuarioCreadorNavigation).WithMany(p => p.TbComDevolucionCompras)
                .HasForeignKey(d => d.IdUsuarioCreador)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_TbComDevolucionCompra_TbSisUsuarios");
        });

        modelBuilder.Entity<TbComEstadosCompra>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK_TbComEstadoCompra");

            entity.Property(e => e.Descripcion).HasMaxLength(200);
            entity.Property(e => e.Nombre).HasMaxLength(100);
        });

        modelBuilder.Entity<TbComEstadosImpuesto>(entity =>
        {
            entity.Property(e => e.Nombre).HasMaxLength(100);
        });

        modelBuilder.Entity<TbComImpuesto>(entity =>
        {
            entity.Property(e => e.Nombre).HasMaxLength(50);
            entity.Property(e => e.Valor).HasColumnType("numeric(18, 4)");

            entity.HasOne(d => d.IdTipoCalculoNavigation).WithMany(p => p.TbComImpuestos)
                .HasForeignKey(d => d.IdTipoCalculo)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_TbComImpuestos_TbComTipoCalculoImpuestos");
        });

        modelBuilder.Entity<TbComImpuestoDetalle>(entity =>
        {
            entity.ToTable("TbComImpuestoDetalle");

            entity.Property(e => e.Nombre).HasMaxLength(50);
            entity.Property(e => e.Valor).HasColumnType("numeric(18, 4)");

            entity.HasOne(d => d.IdDetalleCompraNavigation).WithMany(p => p.TbComImpuestoDetalles)
                .HasForeignKey(d => d.IdDetalleCompra)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_TbComImpuestoDetalle_TbComDetallesCompras");

            entity.HasOne(d => d.IdTipoCalculoNavigation).WithMany(p => p.TbComImpuestoDetalles)
                .HasForeignKey(d => d.IdTipoCalculo)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_TbComImpuestoDetalle_TbComTipoCalculoImpuestos");
        });

        modelBuilder.Entity<TbComImpuestoDetalleDevolucionCompra>(entity =>
        {
            entity.ToTable("TbComImpuestoDetalleDevolucionCompra");

            entity.Property(e => e.Nombre).HasMaxLength(50);
            entity.Property(e => e.Valor).HasColumnType("numeric(18, 4)");

            entity.HasOne(d => d.IdDetalleDevolucionCompraNavigation).WithMany(p => p.TbComImpuestoDetalleDevolucionCompras)
                .HasForeignKey(d => d.IdDetalleDevolucionCompra)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_TbComImpuestoDetalleDevolucionCompra_TbComDetalleDevolucionCompra");

            entity.HasOne(d => d.IdTipoCalculoNavigation).WithMany(p => p.TbComImpuestoDetalleDevolucionCompras)
                .HasForeignKey(d => d.IdTipoCalculo)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_TbComImpuestoDetalleDevolucionCompra_TbComTipoCalculoImpuestos");
        });

        modelBuilder.Entity<TbComMarca>(entity =>
        {
            entity.ToTable("TbComMarca");

            entity.Property(e => e.Descripcion).HasMaxLength(200);
            entity.Property(e => e.Nombre).HasMaxLength(100);
        });

        modelBuilder.Entity<TbComPorcentajeGanancia>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK_TbVenPorcentajeGanancia");

            entity.Property(e => e.PorcentajeGanancia)
                .HasMaxLength(10)
                .IsFixedLength();
            entity.Property(e => e.Valor).HasColumnType("numeric(18, 4)");
        });

        modelBuilder.Entity<TbComProveedores>(entity =>
        {
            entity.Property(e => e.Descripcion).HasMaxLength(500);
            entity.Property(e => e.RazonSocial).HasMaxLength(250);

            entity.HasOne(d => d.IdPersonaNavigation).WithMany(p => p.TbComProveedores)
                .HasForeignKey(d => d.IdPersona)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_TbComProveedores_TbGrlPersonas");
        });

        modelBuilder.Entity<TbComTipoCalculoImpuesto>(entity =>
        {
            entity.Property(e => e.TipoCalculo).HasMaxLength(50);
        });

        modelBuilder.Entity<TbComTipoDevolucionCompra>(entity =>
        {
            entity.ToTable("TbComTipoDevolucionCompra");

            entity.Property(e => e.Nombre).HasMaxLength(100);
        });

        modelBuilder.Entity<TbComTipoMovimientoCredito>(entity =>
        {
            entity.ToTable("TbComTipoMovimientoCredito");

            entity.Property(e => e.Nombre).HasMaxLength(100);
        });

        modelBuilder.Entity<TbComTiposArticulo>(entity =>
        {
            entity.Property(e => e.Descripcion).HasMaxLength(500);
            entity.Property(e => e.Nombre).HasMaxLength(200);
        });

        modelBuilder.Entity<TbComUnidadesMedida>(entity =>
        {
            entity.Property(e => e.Nombre)
                .HasMaxLength(10)
                .IsUnicode(false)
                .IsFixedLength();
        });

        modelBuilder.Entity<TbCompra>(entity =>
        {
            entity.Property(e => e.Documento).HasMaxLength(50);
            entity.Property(e => e.FechaCompra).HasColumnType("datetime");
            entity.Property(e => e.FechaCreacion).HasColumnType("datetime");
            entity.Property(e => e.FechaModificacion).HasColumnType("datetime");

            entity.HasOne(d => d.IdEstadoCompraNavigation).WithMany(p => p.TbCompras)
                .HasForeignKey(d => d.IdEstadoCompra)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_TbCompras_TbComEstadosCompras");

            entity.HasOne(d => d.IdProveedorNavigation).WithMany(p => p.TbCompras)
                .HasForeignKey(d => d.IdProveedor)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_TbCompras_TbComProveedores");

            entity.HasOne(d => d.IdTransaccionNavigation).WithMany(p => p.TbCompras)
                .HasForeignKey(d => d.IdTransaccion)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_TbCompras_TbInvTransacciones");

            entity.HasOne(d => d.IdUsuarioCreadorNavigation).WithMany(p => p.TbCompras)
                .HasForeignKey(d => d.IdUsuarioCreador)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_TbCompras_TbSisUsuarios");
        });

        modelBuilder.Entity<TbContAsientoContable>(entity =>
        {
            entity.ToTable("TbContAsientoContable");

            entity.HasIndex(e => e.IdVenta, "UQ_Asiento_Venta").IsUnique();

            entity.HasIndex(e => e.IdCompra, "UQ_TbContAsientoContable_TbCompra").IsUnique();

            entity.Property(e => e.Concepto).HasMaxLength(300);
            entity.Property(e => e.FechaCreacion).HasColumnType("datetime");

            entity.HasOne(d => d.IdCompraNavigation).WithOne(p => p.TbContAsientoContable)
                .HasForeignKey<TbContAsientoContable>(d => d.IdCompra)
                .HasConstraintName("FK_TbContAsientoContable_Compra");

            entity.HasOne(d => d.IdVentaNavigation).WithOne(p => p.TbContAsientoContable)
                .HasForeignKey<TbContAsientoContable>(d => d.IdVenta)
                .HasConstraintName("FK_TbContAsientoContable_Venta");
        });

        modelBuilder.Entity<TbContCuentaContable>(entity =>
        {
            entity.ToTable("TbContCuentaContable");

            entity.Property(e => e.Codigo).HasMaxLength(500);
            entity.Property(e => e.Nombre).HasMaxLength(300);
        });

        modelBuilder.Entity<TbContPartidaContable>(entity =>
        {
            entity.ToTable("TbContPartidaContable");

            entity.Property(e => e.Debe).HasColumnType("numeric(18, 4)");
            entity.Property(e => e.Haber).HasColumnType("numeric(18, 4)");

            entity.HasOne(d => d.IdAsientoContableNavigation).WithMany(p => p.TbContPartidaContables)
                .HasForeignKey(d => d.IdAsientoContable)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_TbContPartidaContable_TbContAsientoContable");

            entity.HasOne(d => d.IdCuentaContableNavigation).WithMany(p => p.TbContPartidaContables)
                .HasForeignKey(d => d.IdCuentaContable)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_TbContPartidaContable_TbContCuentaContable");
        });

        modelBuilder.Entity<TbGrlCiudades>(entity =>
        {
            entity.Property(e => e.Nombre).HasMaxLength(200);
        });

        modelBuilder.Entity<TbGrlDirecciones>(entity =>
        {
            entity.HasIndex(e => e.IdPersona, "UQ_DireccionPersona_IdPersona").IsUnique();

            entity.Property(e => e.Descripcion).HasMaxLength(500);

            entity.HasOne(d => d.IdCiudadNavigation).WithMany(p => p.TbGrlDirecciones)
                .HasForeignKey(d => d.IdCiudad)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_TbGrlDirecciones_TbGrlCiudades");

            entity.HasOne(d => d.IdPersonaNavigation).WithOne(p => p.TbGrlDireccione)
                .HasForeignKey<TbGrlDirecciones>(d => d.IdPersona)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_TbGrlDirecciones_TbGrlPersonas");
        });

        modelBuilder.Entity<TbGrlPersona>(entity =>
        {
            entity.Property(e => e.Apellidos).HasMaxLength(500);
            entity.Property(e => e.FechaCreacion).HasColumnType("datetime");
            entity.Property(e => e.FechaModificacion).HasColumnType("datetime");
            entity.Property(e => e.Identificacion)
                .HasMaxLength(15)
                .IsFixedLength();
            entity.Property(e => e.Mail).HasMaxLength(200);
            entity.Property(e => e.Nombres).HasMaxLength(500);
            entity.Property(e => e.Telefono).HasMaxLength(10);

            entity.HasOne(d => d.IdTipoIdentificacionNavigation).WithMany(p => p.TbGrlPersonas)
                .HasForeignKey(d => d.IdTipoIdentificacion)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_TbGrlPersonas_TbGrlTipoIdentificacion");
        });

        modelBuilder.Entity<TbGrlTipoIdentificacion>(entity =>
        {
            entity.ToTable("TbGrlTipoIdentificacion");

            entity.Property(e => e.Nombre).HasMaxLength(100);
        });

        modelBuilder.Entity<TbInvAjusteInventario>(entity =>
        {
            entity.ToTable("TbInvAjusteInventario");

            entity.Property(e => e.FechaCreacion).HasColumnType("datetime");
            entity.Property(e => e.FechaReversion).HasColumnType("datetime");
            entity.Property(e => e.Motivo).HasMaxLength(200);

            entity.HasOne(d => d.IdEstadoNavigation).WithMany(p => p.TbInvAjusteInventarios)
                .HasForeignKey(d => d.IdEstado)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_TbInvAjusteInventario_TbInvEstadosAjsutes");

            entity.HasOne(d => d.IdTransaccionNavigation).WithMany(p => p.TbInvAjusteInventarios)
                .HasForeignKey(d => d.IdTransaccion)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_TbInvAjusteInventario_TbInvTransacciones");

            entity.HasOne(d => d.IdUsuarioCreadorNavigation).WithMany(p => p.TbInvAjusteInventarios)
                .HasForeignKey(d => d.IdUsuarioCreador)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_TbInvAjusteInventario_TbSisUsuarios");
        });

        modelBuilder.Entity<TbInvAjusteLote>(entity =>
        {
            entity.ToTable("TbInvAjusteLote");

            entity.Property(e => e.Cantidad).HasColumnType("decimal(18, 4)");
            entity.Property(e => e.PrecioUnitario).HasColumnType("numeric(18, 4)");

            entity.HasOne(d => d.IdDetalleAjusteNavigation).WithMany(p => p.TbInvAjusteLotes)
                .HasForeignKey(d => d.IdDetalleAjuste)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_TbInvAjusteLote_TbInvDetalleAjusteInventario");

            entity.HasOne(d => d.IdLoteNavigation).WithMany(p => p.TbInvAjusteLotes)
                .HasForeignKey(d => d.IdLote)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_TbInvAjusteLote_TbInvLote");

            entity.HasOne(d => d.IdMovimientoNavigation).WithMany(p => p.TbInvAjusteLotes)
                .HasForeignKey(d => d.IdMovimiento)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_TbInvAjusteLote_TbInvMovimiento");
        });

        modelBuilder.Entity<TbInvConsumoLote>(entity =>
        {
            entity.ToTable("TbInvConsumoLote");

            entity.Property(e => e.Cantidad).HasColumnType("numeric(18, 4)");
            entity.Property(e => e.PrecioUnitario).HasColumnType("numeric(18, 4)");

            entity.HasOne(d => d.IdDetalleVentaNavigation).WithMany(p => p.TbInvConsumoLotes)
                .HasForeignKey(d => d.IdDetalleVenta)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_TbInvConsumoLote_TbVenDetalleVenta");

            entity.HasOne(d => d.IdLoteNavigation).WithMany(p => p.TbInvConsumoLotes)
                .HasForeignKey(d => d.IdLote)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_TbInvConsumoLote_TbInvLote1");

            entity.HasOne(d => d.IdMovimientoNavigation).WithMany(p => p.TbInvConsumoLotes)
                .HasForeignKey(d => d.IdMovimiento)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_TbInvConsumoLote_TbInvMovimiento");
        });

        modelBuilder.Entity<TbInvDetalleAjusteInventario>(entity =>
        {
            entity.ToTable("TbInvDetalleAjusteInventario");

            entity.Property(e => e.Cantidad).HasColumnType("numeric(18, 4)");
            entity.Property(e => e.CostoUnitario).HasColumnType("numeric(18, 4)");

            entity.HasOne(d => d.IdAjusteInventarioNavigation).WithMany(p => p.TbInvDetalleAjusteInventarios)
                .HasForeignKey(d => d.IdAjusteInventario)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_TbInvDetalleAjusteInventario_TbInvAjusteInventario");

            entity.HasOne(d => d.IdLoteNavigation).WithMany(p => p.TbInvDetalleAjusteInventarios)
                .HasForeignKey(d => d.IdLote)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_TbInvDetalleAjusteInventario_TbInvLote");
        });

        modelBuilder.Entity<TbInvDevolucionLote>(entity =>
        {
            entity.ToTable("TbInvDevolucionLote");

            entity.Property(e => e.Cantidad).HasColumnType("numeric(18, 4)");
            entity.Property(e => e.CostoUnitario).HasColumnType("numeric(18, 4)");

            entity.HasOne(d => d.IdDetalleDevolucionCompraNavigation).WithMany(p => p.TbInvDevolucionLotes)
                .HasForeignKey(d => d.IdDetalleDevolucionCompra)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_TbInvDevolucionLote_TbComDetalleDevolucionCompra");

            entity.HasOne(d => d.IdLoteNavigation).WithMany(p => p.TbInvDevolucionLotes)
                .HasForeignKey(d => d.IdLote)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_TbInvDevolucionLote_TbInvLote");

            entity.HasOne(d => d.IdMovimientoNavigation).WithMany(p => p.TbInvDevolucionLotes)
                .HasForeignKey(d => d.IdMovimiento)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_TbInvDevolucionLote_TbInvMovimiento");
        });

        modelBuilder.Entity<TbInvEstadosAjuste>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK_TbInvEstadosAjsutes");

            entity.Property(e => e.Descripcion).HasMaxLength(100);
            entity.Property(e => e.Nombre).HasMaxLength(50);
        });

        modelBuilder.Entity<TbInvImpuestosDetalleAjuste>(entity =>
        {
            entity.ToTable("TbInvImpuestosDetalleAjuste");

            entity.Property(e => e.Nombre).HasMaxLength(50);
            entity.Property(e => e.Valor).HasColumnType("numeric(18, 4)");

            entity.HasOne(d => d.IdDetalleAjusteNavigation).WithMany(p => p.TbInvImpuestosDetalleAjustes)
                .HasForeignKey(d => d.IdDetalleAjuste)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_TbInvImpuestosDetalleAjuste_TbInvDetalleAjusteInventario");

            entity.HasOne(d => d.IdTipoCalculoNavigation).WithMany(p => p.TbInvImpuestosDetalleAjustes)
                .HasForeignKey(d => d.IdTipoCalculo)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_TbInvImpuestosDetalleAjuste_TbComTipoCalculoImpuestos");
        });

        modelBuilder.Entity<TbInvLote>(entity =>
        {
            entity.ToTable("TbInvLote");

            entity.Property(e => e.Codigo).HasMaxLength(50);
            entity.Property(e => e.CostoUnitario).HasColumnType("decimal(18, 4)");
            entity.Property(e => e.FechaIngreso).HasColumnType("datetime");
            entity.Property(e => e.NumeroLote).HasMaxLength(50);
            entity.Property(e => e.StockDisponible).HasColumnType("numeric(18, 4)");
            entity.Property(e => e.StockMinimo).HasColumnType("numeric(18, 4)");

            entity.HasOne(d => d.IdDetalleCompraNavigation).WithMany(p => p.TbInvLotes)
                .HasForeignKey(d => d.IdDetalleCompra)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_TbInvLote_TbComDetallesCompras");

            entity.HasOne(d => d.IdMovimientoNavigation).WithMany(p => p.TbInvLotes)
                .HasForeignKey(d => d.IdMovimiento)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_TbInvLote_TbInvMovimiento");
        });

        modelBuilder.Entity<TbInvMovimiento>(entity =>
        {
            entity.ToTable("TbInvMovimiento");

            entity.Property(e => e.Fecha).HasColumnType("datetime");
            entity.Property(e => e.Referencia).HasMaxLength(200);

            entity.HasOne(d => d.IdTransaccionInventarioNavigation).WithMany(p => p.TbInvMovimientos)
                .HasForeignKey(d => d.IdTransaccionInventario)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_TbInvMovimiento_TbInvTransacciones");
        });

        modelBuilder.Entity<TbInvTransacciones>(entity =>
        {
            entity.Property(e => e.Nombre).HasMaxLength(200);
        });

        modelBuilder.Entity<TbPedDetallesPedido>(entity =>
        {
            entity.Property(e => e.Cantidad).HasColumnType("numeric(18, 4)");
            entity.Property(e => e.Descripcion).HasMaxLength(200);
            entity.Property(e => e.ImpuestoValor).HasColumnType("numeric(18, 4)");
            entity.Property(e => e.ValorCompra).HasColumnType("numeric(18, 4)");
            entity.Property(e => e.ValorTotal).HasColumnType("numeric(18, 4)");

            entity.HasOne(d => d.IdArticuloNavigation).WithMany(p => p.TbPedDetallesPedidos)
                .HasForeignKey(d => d.IdArticulo)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_TbPedDetallesPedidos_TbComArticulos");

            entity.HasOne(d => d.IdPedidoNavigation).WithMany(p => p.TbPedDetallesPedidos)
                .HasForeignKey(d => d.IdPedido)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_TbPedDetallesPedidos_TbPedidos");
        });

        modelBuilder.Entity<TbPedEstadosPedido>(entity =>
        {
            entity.Property(e => e.Descripcion).HasMaxLength(200);
            entity.Property(e => e.Nombre).HasMaxLength(100);
        });

        modelBuilder.Entity<TbPedidos>(entity =>
        {
            entity.Property(e => e.Descripcion).HasMaxLength(500);
            entity.Property(e => e.FechaCreacion).HasColumnType("datetime");
            entity.Property(e => e.FechaEntrega).HasColumnType("datetime");
            entity.Property(e => e.FechaModificacion).HasColumnType("datetime");

            entity.HasOne(d => d.IdEstadoPedidoNavigation).WithMany(p => p.TbPedidos)
                .HasForeignKey(d => d.IdEstadoPedido)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_TbPedidos_TbPedEstadosPedidos");

            entity.HasOne(d => d.IdProveedorNavigation).WithMany(p => p.TbPedidos)
                .HasForeignKey(d => d.IdProveedor)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_TbPedidos_TbComProveedores");

            entity.HasOne(d => d.IdUsuarioCreadorNavigation).WithMany(p => p.TbPedidos)
                .HasForeignKey(d => d.IdUsuarioCreador)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_TbPedidos_TbSisUsuarios");
        });

        modelBuilder.Entity<TbSisMenu>(entity =>
        {
            entity.ToTable("TbSisMenu");

            entity.Property(e => e.Nombre).HasMaxLength(200);
            entity.Property(e => e.Url).HasMaxLength(200);
        });

        modelBuilder.Entity<TbSisPermisosRol>(entity =>
        {
            entity.ToTable("TbSisPermisosRol");

            entity.HasOne(d => d.IdMenuNavigation).WithMany(p => p.TbSisPermisosRols)
                .HasForeignKey(d => d.IdMenu)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_TbSisPermisosRol_TbSisMenu");

            entity.HasOne(d => d.IdRolNavigation).WithMany(p => p.TbSisPermisosRols)
                .HasForeignKey(d => d.IdRol)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_TbSisPermisosRol_TbSisRol");
        });

        modelBuilder.Entity<TbSisRol>(entity =>
        {
            entity.ToTable("TbSisRol");

            entity.Property(e => e.Nombre).HasMaxLength(200);
        });

        modelBuilder.Entity<TbSisUsuario>(entity =>
        {
            entity.Property(e => e.NombreUsuario).HasMaxLength(200);

            entity.HasOne(d => d.IdPersonaNavigation).WithMany(p => p.TbSisUsuarios)
                .HasForeignKey(d => d.IdPersona)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_TbSisUsuarios_TbGrlPersonas");

            entity.HasOne(d => d.IdRolNavigation).WithMany(p => p.TbSisUsuarios)
                .HasForeignKey(d => d.IdRol)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_TbSisUsuarios_TbSisRol");
        });

        modelBuilder.Entity<TbVenDetalleDevolucionVenta>(entity =>
        {
            entity.Property(e => e.Id).ValueGeneratedNever();
            entity.Property(e => e.Cantidad).HasColumnType("numeric(18, 4)");
            entity.Property(e => e.Motivo)
                .HasMaxLength(200)
                .IsFixedLength();

            entity.HasOne(d => d.IdDetalleVentaNavigation).WithMany(p => p.TbVenDetalleDevolucionVenta)
                .HasForeignKey(d => d.IdDetalleVenta)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_TbVenDetalleDevolucionVenta_TbVenDetalleVenta");

            entity.HasOne(d => d.IdDevolucionVentaNavigation).WithMany(p => p.TbVenDetalleDevolucionVenta)
                .HasForeignKey(d => d.IdDevolucionVenta)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_TbVenDetalleDevolucionVenta_TbVenDevolucionVenta");
        });

        modelBuilder.Entity<TbVenDetallePago>(entity =>
        {
            entity.ToTable("TbVenDetallePago");

            entity.Property(e => e.FechaPago).HasColumnType("datetime");
            entity.Property(e => e.Nota).HasMaxLength(500);
            entity.Property(e => e.NumeroComprobante).HasMaxLength(100);
            entity.Property(e => e.Valor).HasColumnType("numeric(18, 4)");

            entity.HasOne(d => d.IdPagoVentaNavigation).WithMany(p => p.TbVenDetallePagos)
                .HasForeignKey(d => d.IdPagoVenta)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_TbVenDetallePago_TbVenPagoVenta");

            entity.HasOne(d => d.IdTipoPagoNavigation).WithMany(p => p.TbVenDetallePagos)
                .HasForeignKey(d => d.IdTipoPago)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_TbVenDetallePago_TbVenTipoPago");
        });

        modelBuilder.Entity<TbVenDetalleVenta>(entity =>
        {
            entity.Property(e => e.Cantidad).HasColumnType("numeric(18, 4)");
            entity.Property(e => e.Descripcion).HasMaxLength(200);
            entity.Property(e => e.FechaVencimiento).HasColumnType("datetime");
            entity.Property(e => e.ValorCompra).HasColumnType("numeric(18, 4)");
            entity.Property(e => e.ValorVenta).HasColumnType("numeric(18, 4)");

            entity.HasOne(d => d.IdArticuloNavigation).WithMany(p => p.TbVenDetalleVenta)
                .HasForeignKey(d => d.IdArticulo)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_TbVenDetalleVenta_TbComArticulos");

            entity.HasOne(d => d.IdVentaNavigation).WithMany(p => p.TbVenDetalleVenta)
                .HasForeignKey(d => d.IdVenta)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_TbVenDetalleVenta_TbVentas");
        });

        modelBuilder.Entity<TbVenDevolucionVenta>(entity =>
        {
            entity.Property(e => e.Id).ValueGeneratedNever();
            entity.Property(e => e.FechaCreacion).HasColumnType("datetime");
            entity.Property(e => e.FechaReversion).HasColumnType("datetime");
            entity.Property(e => e.Motivo)
                .HasMaxLength(200)
                .IsFixedLength();

            entity.HasOne(d => d.IdVentaNavigation).WithMany(p => p.TbVenDevolucionVenta)
                .HasForeignKey(d => d.IdVenta)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_TbVenDevolucionVenta_TbVentas");
        });

        modelBuilder.Entity<TbVenEstadosVenta>(entity =>
        {
            entity.Property(e => e.Descripcion).HasMaxLength(200);
            entity.Property(e => e.Nombre).HasMaxLength(100);
        });

        modelBuilder.Entity<TbVenPagoVenta>(entity =>
        {
            entity.HasIndex(e => e.IdVenta, "UQ_TbVenPagoVenta_IdVenta").IsUnique();

            entity.Property(e => e.FechaCreacion).HasColumnType("datetime");
            entity.Property(e => e.FechaPago).HasColumnType("datetime");
            entity.Property(e => e.Nota).HasMaxLength(500);
            entity.Property(e => e.SaldoPendiente).HasColumnType("numeric(18, 4)");
            entity.Property(e => e.TotalPagado).HasColumnType("numeric(18, 4)");
            entity.Property(e => e.TotalVenta).HasColumnType("numeric(18, 4)");

            entity.HasOne(d => d.IdEstadoPagoNavigation).WithMany(p => p.TbVenPagoVenta)
                .HasForeignKey(d => d.IdEstadoPago)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_TbVenPagoVenta_TbVentEstadosPago");

            entity.HasOne(d => d.IdVentaNavigation).WithOne(p => p.TbVenPagoVentum)
                .HasForeignKey<TbVenPagoVenta>(d => d.IdVenta)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_TbVenPagoVenta_TbVentas");
        });

        modelBuilder.Entity<TbVenTipoPago>(entity =>
        {
            entity.ToTable("TbVenTipoPago");

            entity.Property(e => e.Nombre).HasMaxLength(50);
        });

        modelBuilder.Entity<TbVentEstadosPago>(entity =>
        {
            entity.ToTable("TbVentEstadosPago");

            entity.Property(e => e.Nombre).HasMaxLength(50);
        });

        modelBuilder.Entity<TbVenta>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK_TbVenta");

            entity.Property(e => e.Documento).HasMaxLength(50);
            entity.Property(e => e.FechaCreacion).HasColumnType("datetime");
            entity.Property(e => e.FechaModificacion).HasColumnType("datetime");
            entity.Property(e => e.FechaVenta).HasColumnType("datetime");

            entity.HasOne(d => d.IdClienteNavigation).WithMany(p => p.TbVenta)
                .HasForeignKey(d => d.IdCliente)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_TbVentas_TbComClientes");

            entity.HasOne(d => d.IdEstadoVentaNavigation).WithMany(p => p.TbVenta)
                .HasForeignKey(d => d.IdEstadoVenta)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_TbVentas_TbVenEstadosVentas");

            entity.HasOne(d => d.IdTransaccionNavigation).WithMany(p => p.TbVenta)
                .HasForeignKey(d => d.IdTransaccion)
                .HasConstraintName("FK_TbVentas_TbInvTransacciones");

            entity.HasOne(d => d.IdUsuarioCreadorNavigation).WithMany(p => p.TbVenta)
                .HasForeignKey(d => d.IdUsuarioCreador)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_TbVentas_TbSisUsuarios");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
