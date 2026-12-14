namespace InfusionesLitoral.Entities.DTOs;

public class EmpleadoDto
{
    public int Id { get; set; }
    public string Legajo { get; set; } = string.Empty;
    public string Dni { get; set; } = string.Empty;
    public string Nombre { get; set; } = string.Empty;
    public string Apellido { get; set; } = string.Empty;
    public string NombreCompleto => $"{Apellido}, {Nombre}";
    public DateTime FechaIngreso { get; set; }
    public int AreaId { get; set; }
    public string AreaNombre { get; set; } = string.Empty;
    public int RolId { get; set; }
    public string RolNombre { get; set; } = string.Empty;
    public decimal SueldoBase { get; set; }
    public bool Activo { get; set; } = true;
    public string Estado => Activo ? "Activo" : "Inactivo";

    public override string ToString() => $"{Legajo} - {NombreCompleto}";
}
