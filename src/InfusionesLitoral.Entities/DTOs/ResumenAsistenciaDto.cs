namespace InfusionesLitoral.Entities.DTOs;

public class ResumenAsistenciaDto
{
    public int CantidadRegistros { get; set; }
    public int CantidadEmpleados { get; set; }
    public int DiasConDemoraPenalizable { get; set; }
    public decimal TotalHorasExtras { get; set; }
}
