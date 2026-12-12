using InfusionesLitoral.Entities.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace InfusionesLitoral.Entities.Models
{
    public class ConceptoSalarial
    {
        public int Id { get; set; }
        public string Nombre { get; set; } = string.Empty;
        public TipoConcepto Tipo { get; set; }
        public TipoCalculoConcepto TipoCalculo { get; set; }
        public decimal Valor { get; set; }
        public bool Activo { get; set; } = true;

        public override string ToString() => Nombre;
    }
}
