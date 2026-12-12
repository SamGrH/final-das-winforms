using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace InfusionesLitoral.Entities.Models
{
    public class Feriado
    {
        public int Id { get; set; }
        public DateTime Fecha { get; set; }
        public string Descripcion { get; set; } = string.Empty;

        public override string ToString() => $"{Fecha:dd/MM/yyyy} - {Descripcion}";
    }
}
