using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace InfusionesLitoral.Entities.Models
{
    public class Empleado
    {
        public int Id { get; set; }
        public string Legajo { get; set; } = string.Empty;
        public string Dni { get; set; } = string.Empty;
        public string Nombre { get; set; } = string.Empty;
        public string Apellido { get; set; } = string.Empty;
        public DateTime FechaIngreso { get; set; }
        public int AreaId { get; set; }
        public int RolId { get; set; }
        public bool Activo { get; set; } = true;

        public Area? Area { get; set; }
        public Rol? Rol { get; set; }
        public ICollection<RegistroAsistencia> RegistrosAsistencia { get; set; } = new List<RegistroAsistencia>();
        public ICollection<Liquidacion> Liquidaciones { get; set; } = new List<Liquidacion>();

        public string NombreCompleto => $"{Apellido}, {Nombre}";
        public decimal SueldoBase => Rol?.SueldoBase ?? 0m;

        public override string ToString() => $"{Legajo} - {NombreCompleto}";
    }
}
