using System;
using System.Collections.Generic;

namespace SistemaTienda.DTO
{
    public class DetalleDevolucionCompraCreacionDTO
    {
        public int IdArticulo { get; set; }
        public decimal Cantidad { get; set; }

        public decimal Valor { get; set; }
        public bool Estado { get; set; }
        public List<DetalleDevolucionCompraImpuestoDTO> ImpuestosDetalleDTO { get; set; } = new List<DetalleDevolucionCompraImpuestoDTO>();
    }
}
