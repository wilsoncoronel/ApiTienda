namespace SistemaTienda.DTO.Alertas;

public class AlertaCaducidadDTO
{
    public int IdArticulo { get; set; }
    public string NombreArticulo { get; set; } = string.Empty;
    public int IdLote { get; set; }
    public string? NumeroLote { get; set; }
    public decimal CantidadDisponible { get; set; }
    public DateOnly FechaExpiracion { get; set; }
    public int DiasRestantes { get; set; }
}
