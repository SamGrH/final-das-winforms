namespace InfusionesLitoral.Entities.DTOs;

public class EstadoPeriodoLiquidacionDto
{
    public bool EsPeriodoFuturo { get; set; }
    public int EmpleadosActivosEnPeriodo { get; set; }
    public int EmpleadosYaLiquidados { get; set; }
    public int EmpleadosPendientes { get; set; }
    public int CantidadAsistencias { get; set; }
}
