using System.Collections.Generic;

namespace SistemaTienda.DTO
{
    public class DetalleAjusteInventarioCompletoDTO
    {
        public int Id { get; set; }

        public int IdLote { get; set; }

        public decimal Cantidad { get; set; }

        public decimal CostoUnitario { get; set; }

        public bool Estado { get; set; }

        public List<ImpuestoCompraDTO> ImpuestosCompra { get; set; } = new List<ImpuestoCompraDTO>();
    }
}