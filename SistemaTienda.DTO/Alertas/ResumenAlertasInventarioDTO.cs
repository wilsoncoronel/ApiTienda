namespace SistemaTienda.DTO.Alertas;

public class ResumenAlertasInventarioDTO
{
    public int TotalStockBajo { get; set; }
    public int TotalProximosACaducar { get; set; }
    public int TotalCaducados { get; set; }
    public List<AlertaStockDTO> StockBajo { get; set; } = new();
    public List<AlertaCaducidadDTO> ProximosACaducar { get; set; } = new();
    public List<AlertaCaducidadDTO> Caducados { get; set; } = new();
}
