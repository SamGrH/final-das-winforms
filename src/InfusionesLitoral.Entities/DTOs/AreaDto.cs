namespace InfusionesLitoral.Entities.DTOs;

public class AreaDto
{
    public int Id { get; set; }
    public string Nombre { get; set; } = string.Empty;
    public bool Activo { get; set; } = true;
    public string Estado => Activo ? "Activo" : "Inactivo";

    public override string ToString() => Nombre;
}
