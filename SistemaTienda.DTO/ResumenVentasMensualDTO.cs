using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SistemaTienda.DTO
{
    public class ResumenVentasMensualDTO
    {
        public DateOnly FechaVenta { get; set; }
        public ArticuloMinDTO Articulo { get; set; }
        public decimal CantidadVendida { get; set; }
        public decimal ValorVenta { get; set; }
        public decimal ValorCompra { get; set; }
        public decimal UtilidadBruta { get; set; }
    }
}
