using InfusionesLitoral.Entities.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace InfusionesLitoral.Entities.Models
{
    public class LiquidacionDetalle
    {
        public int Id { get; set; }
        public int LiquidacionId { get; set; }
        public TipoDetalleLiquidacion Tipo { get; set; }
        public string Descripcion { get; set; } = string.Empty;
        public decimal Cantidad { get; set; } = 1m;
        public decimal Monto { get; set; }

        public Liquidacion? Liquidacion { get; set; }
    }
}
