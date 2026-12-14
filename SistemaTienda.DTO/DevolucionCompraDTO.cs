using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SistemaTienda.DTO
{
    public class DevolucionCompraDTO
    {
        public int Id { get; set; }
        public int IdTipoDevolucion { get; set; }
        public TipoDevolucionDTO TipoDevolucionDTO { get; set; } = null!;
        public DateTime FechaCreacion { get; set; }
        public int Estado { get; set; }
        public string Motivo { get; set; } = string.Empty;
        public int IdProveedor { get; set; }
        public int IdUsuarioCreador { get; set; }
        public ProveedorDTO ProveedorDTO { get; set; } = null!;
        public List<DetalleDevolucionCompraDTO> Detalles { get; set; } = new();
    }
}
