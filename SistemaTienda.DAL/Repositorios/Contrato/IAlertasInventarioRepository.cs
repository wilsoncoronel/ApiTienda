using System.Linq.Expressions;
using SistemaTienda.DAL.Repositorios.Proyecciones;
using SistemaTienda.Model;

namespace SistemaTienda.DAL.Repositorios.Contrato;

public interface IAlertasInventarioRepository
{
    Task<List<StockAlerta>> ObtenerStockBajoAsync(decimal stockMinimo);
    Task<List<LoteAlerta>> ObtenerLotesAsync(Expression<Func<TbInvLote, bool>> filtroFecha);
}
