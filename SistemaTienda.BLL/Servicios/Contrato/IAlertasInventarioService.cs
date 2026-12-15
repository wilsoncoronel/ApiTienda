using SistemaTienda.DTO.Alertas;

namespace SistemaTienda.BLL.Servicios.Contrato;

public interface IAlertasInventarioService
{
    Task<ResumenAlertasInventarioDTO> ObtenerResumenAsync();
    Task<List<AlertaStockDTO>> ObtenerStockBajoAsync();
    Task<List<AlertaCaducidadDTO>> ObtenerProximosACaducarAsync();
    Task<List<AlertaCaducidadDTO>> ObtenerCaducadosAsync();
}
