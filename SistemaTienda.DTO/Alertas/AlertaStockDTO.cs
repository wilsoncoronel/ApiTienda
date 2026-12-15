namespace SistemaTienda.DTO.Alertas;

public class AlertaStockDTO
{
    public int IdArticulo { get; set; }
    public string NombreArticulo { get; set; } = string.Empty;
    public decimal StockDisponible { get; set; }
    public int StockMinimo { get; set; }
}
