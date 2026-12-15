using System.Linq.Expressions;
using SistemaTienda.BLL.Servicios.Contrato;
using SistemaTienda.DAL.Repositorios.Contrato;
using SistemaTienda.DAL.Repositorios.Proyecciones;
using SistemaTienda.DTO.Alertas;
using SistemaTienda.Model;

namespace SistemaTienda.BLL.Servicios;

public class AlertasInventarioService : IAlertasInventarioService
{
    private const int StockMinimo = 6;
    private readonly IAlertasInventarioRepository _repository;
    private readonly TimeProvider _timeProvider;

    public AlertasInventarioService(IAlertasInventarioRepository repository, TimeProvider timeProvider)
    {
        _repository = repository;
        _timeProvider = timeProvider;
    }

    public async Task<ResumenAlertasInventarioDTO> ObtenerResumenAsync()
    {
        var fechaActual = ObtenerFechaActual();
        var stockBajo = await ObtenerStockBajoAsync();
        var proximos = await ObtenerProximosACaducarAsync(fechaActual);
        var caducados = await ObtenerCaducadosAsync(fechaActual);

        return new ResumenAlertasInventarioDTO
        {
            TotalStockBajo = stockBajo.Count,
            TotalProximosACaducar = proximos.Count,
            TotalCaducados = caducados.Count,
            StockBajo = stockBajo,
            ProximosACaducar = proximos,
            Caducados = caducados
        };
    }

    public async Task<List<AlertaStockDTO>> ObtenerStockBajoAsync()
    {
        var articulos = await _repository.ObtenerStockBajoAsync(StockMinimo);
        return articulos.Select(a => new AlertaStockDTO
        {
            IdArticulo = a.IdArticulo,
            NombreArticulo = a.NombreArticulo,
            StockDisponible = a.StockDisponible,
            StockMinimo = StockMinimo
        }).ToList();
    }

    public Task<List<AlertaCaducidadDTO>> ObtenerProximosACaducarAsync()
        => ObtenerProximosACaducarAsync(ObtenerFechaActual());

    public Task<List<AlertaCaducidadDTO>> ObtenerCaducadosAsync()
        => ObtenerCaducadosAsync(ObtenerFechaActual());

    private Task<List<AlertaCaducidadDTO>> ObtenerProximosACaducarAsync(DateOnly fechaActual)
    {
        Expression<Func<TbInvLote, bool>> filtro = l =>
            l.FechaExpiracion.HasValue
            && fechaActual >= l.FechaExpiracion.Value.AddMonths(-1)
            && fechaActual <= l.FechaExpiracion.Value;
        return ObtenerAlertasCaducidadAsync(filtro, fechaActual);
    }

    private Task<List<AlertaCaducidadDTO>> ObtenerCaducadosAsync(DateOnly fechaActual)
    {
        Expression<Func<TbInvLote, bool>> filtro = l =>
            l.FechaExpiracion.HasValue && l.FechaExpiracion.Value < fechaActual;
        return ObtenerAlertasCaducidadAsync(filtro, fechaActual);
    }

    private async Task<List<AlertaCaducidadDTO>> ObtenerAlertasCaducidadAsync(
        Expression<Func<TbInvLote, bool>> filtro, DateOnly fechaActual)
    {
        List<LoteAlerta> lotes = await _repository.ObtenerLotesAsync(filtro);
        return lotes.Select(l => new AlertaCaducidadDTO
        {
            IdArticulo = l.IdArticulo,
            NombreArticulo = l.NombreArticulo,
            IdLote = l.IdLote,
            NumeroLote = l.NumeroLote,
            CantidadDisponible = l.CantidadDisponible,
            FechaExpiracion = l.FechaExpiracion,
            DiasRestantes = l.FechaExpiracion.DayNumber - fechaActual.DayNumber
        }).ToList();
    }

    private DateOnly ObtenerFechaActual()
        => DateOnly.FromDateTime(_timeProvider.GetLocalNow().DateTime);
}
