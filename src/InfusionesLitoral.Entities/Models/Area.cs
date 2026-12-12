using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace InfusionesLitoral.Entities.Models;

public class Area
{
    public int Id { get; set; }
    public string Nombre { get; set; } = string.Empty;
    public bool Activo { get; set; } = true;

    public ICollection<Rol> Roles { get; set; } = new List<Rol>();
    public ICollection<Empleado> Empleados { get; set; } = new List<Empleado>();

    public override string ToString() => Nombre;
}

