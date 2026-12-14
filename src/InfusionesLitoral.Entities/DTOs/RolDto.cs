namespace InfusionesLitoral.Entities.DTOs;

public class RolDto
{
    public int Id { get; set; }
    public int AreaId { get; set; }
    public string AreaNombre { get; set; } = string.Empty;
    public string Nombre { get; set; } = string.Empty;
    public decimal SueldoBase { get; set; }
    public bool Activo { get; set; } = true;
    public string Estado => Activo ? "Activo" : "Inactivo";

    public override string ToString() => Nombre;
}
