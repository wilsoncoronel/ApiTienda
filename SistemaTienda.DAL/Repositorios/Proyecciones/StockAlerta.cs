namespace SistemaTienda.DAL.Repositorios.Proyecciones;

public class StockAlerta
{
    public int IdArticulo { get; set; }
    public string NombreArticulo { get; set; } = string.Empty;
    public decimal StockDisponible { get; set; }
}
