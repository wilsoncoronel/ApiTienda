namespace SistemaTienda.DTO
{
    public class DetalleAjusteInventarioCrearDTO
    {
        public int IdAjusteInventario { get; set; }
        public int? IdArticulo { get; set; }
        public int IdLote { get; set; }

        public decimal Cantidad { get; set; }

        public decimal CostoUnitario { get; set; }

        public bool Estado { get; set; }
    }
}
