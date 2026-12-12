using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace InfusionesLitoral.Entities.Models;

public class Rol
{
    public int Id { get; set; }
    public int AreaId { get; set; }
    public string Nombre { get; set; } = string.Empty;
    public decimal SueldoBase { get; set; }
    public bool Activo { get; set; } = true;

    public Area? Area { get; set; }
    public ICollection<Empleado> Empleados { get; set; } = new List<Empleado>();

    public override string ToString() => Nombre;
}

