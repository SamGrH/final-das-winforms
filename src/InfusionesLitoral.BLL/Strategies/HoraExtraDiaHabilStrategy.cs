using InfusionesLitoral.BLL.Services;
using InfusionesLitoral.Entities.Enums;

namespace InfusionesLitoral.BLL.Strategies;

public class HoraExtraDiaHabilStrategy : ICalculoHoraExtraStrategy
{
    private const decimal Recargo = 1.5m; // +50%

    public TipoDetalleLiquidacion TipoDetalle => TipoDetalleLiquidacion.HoraExtra50;
    public string Descripcion => "Horas extras al 50% (lunes a viernes)";

    public decimal CalcularCantidadHoras(TimeSpan horaEntrada, TimeSpan horaSalida)
        => CalculadoraAsistencia.CalcularHorasExtrasDiaHabil(horaEntrada, horaSalida);

    public decimal Calcular(decimal valorHoraNormal, decimal cantidadHoras)
        => Math.Round(valorHoraNormal * Recargo * cantidadHoras, 2);
}