using System.Linq.Expressions;
using Microsoft.EntityFrameworkCore;
using SistemaTienda.DAL.DBContext;
using SistemaTienda.DAL.Repositorios.Contrato;
using SistemaTienda.DAL.Repositorios.Proyecciones;
using SistemaTienda.Model;

namespace SistemaTienda.DAL.Repositorios;

public class AlertasInventarioRepository : IAlertasInventarioRepository
{
    private readonly TiendaDbContext _context;

    public AlertasInventarioRepository(TiendaDbContext context)
    {
        _context = context;
    }

    private IQueryable<TbInvLote> LotesElegibles()
    {
        return _context.TbInvLotes.AsNoTracking()
            .Where(l => l.Estado
                && l.IdDetalleCompraNavigation.IdArticuloNavigation.Estado
                && l.IdDetalleCompraNavigation.IdArticuloNavigation.EstadoVisual
                && !_context.TbInvMovimientos.Any(m => m.IdMovimientoOrigen == l.IdMovimiento));
    }

    private IQueryable<StockAlerta> ConsultarStockBajo(decimal stockMinimo)
    {
        return LotesElegibles()
            .GroupBy(l => new
            {
                l.IdDetalleCompraNavigation.IdArticulo,
                l.IdDetalleCompraNavigation.IdArticuloNavigation.Nombre
            })
            .Select(g => new StockAlerta
            {
                IdArticulo = g.Key.IdArticulo,
                NombreArticulo = g.Key.Nombre,
                StockDisponible = g.Sum(l => l.StockDisponible)
            })
            .Where(a => a.StockDisponible <= stockMinimo)
            .OrderBy(a => a.NombreArticulo)
            .ThenBy(a => a.IdArticulo);
    }

    private IQueryable<LoteAlerta> ConsultarLotes(Expression<Func<TbInvLote, bool>> filtroFecha)
    {
        return LotesElegibles()
            .Where(l => l.StockDisponible > 0 && l.FechaExpiracion.HasValue)
            .Where(filtroFecha)
            .Select(l => new LoteAlerta
            {
                IdArticulo = l.IdDetalleCompraNavigation.IdArticulo,
                NombreArticulo = l.IdDetalleCompraNavigation.IdArticuloNavigation.Nombre,
                IdLote = l.Id,
                NumeroLote = l.NumeroLote,
                CantidadDisponible = l.StockDisponible,
                FechaExpiracion = l.FechaExpiracion!.Value
            })
            .OrderBy(l => l.FechaExpiracion)
            .ThenBy(l => l.IdLote);
    }

    public Task<List<StockAlerta>> ObtenerStockBajoAsync(decimal stockMinimo)
        => ConsultarStockBajo(stockMinimo).ToListAsync();

    public Task<List<LoteAlerta>> ObtenerLotesAsync(Expression<Func<TbInvLote, bool>> filtroFecha)
        => ConsultarLotes(filtroFecha).ToListAsync();
}
