using Microsoft.AspNetCore.Mvc;
using SistemaTienda.API.Utilidad;
using SistemaTienda.BLL.Servicios.Contrato;
using SistemaTienda.DTO.Alertas;

namespace SistemaTienda.API.Controllers;

[Route("api/[controller]")]
[ApiController]
public class AlertasInventarioController : ControllerBase
{
    private readonly IAlertasInventarioService _service;

    public AlertasInventarioController(IAlertasInventarioService service)
    {
        _service = service;
    }

    [HttpGet("Resumen")]
    public async Task<IActionResult> Resumen()
    {
        return Ok(new Response<ResumenAlertasInventarioDTO>
        {
            status = true,
            Value = await _service.ObtenerResumenAsync(),
            msg = "Resumen de alertas cargado con exito."
        });
    }

    [HttpGet("StockBajo")]
    public async Task<IActionResult> StockBajo()
    {
        return Ok(new Response<List<AlertaStockDTO>>
        {
            status = true,
            Value = await _service.ObtenerStockBajoAsync(),
            msg = "Alertas de stock bajo cargadas con exito."
        });
    }

    [HttpGet("ProximosACaducar")]
    public async Task<IActionResult> ProximosACaducar()
    {
        return Ok(new Response<List<AlertaCaducidadDTO>>
        {
            status = true,
            Value = await _service.ObtenerProximosACaducarAsync(),
            msg = "Alertas de lotes proximos a caducar cargadas con exito."
        });
    }

    [HttpGet("Caducados")]
    public async Task<IActionResult> Caducados()
    {
        return Ok(new Response<List<AlertaCaducidadDTO>>
        {
            status = true,
            Value = await _service.ObtenerCaducadosAsync(),
            msg = "Alertas de lotes caducados cargadas con exito."
        });
    }
}
