using InfusionesLitoral.BLL.Services;
using InfusionesLitoral.Entities.Enums;

namespace InfusionesLitoral.BLL.Strategies;

public class HoraExtraNoHabilStrategy : ICalculoHoraExtraStrategy
{
    private const decimal Recargo = 2.0m; // +100%

    public TipoDetalleLiquidacion TipoDetalle => TipoDetalleLiquidacion.HoraExtra100;
    public string Descripcion => "Horas extras al 100% (sábados, domingos y feriados)";

    public decimal CalcularCantidadHoras(TimeSpan horaEntrada, TimeSpan horaSalida)
        => CalculadoraAsistencia.CalcularHorasExtrasDiaNoHabil(horaEntrada, horaSalida);

    public decimal Calcular(decimal valorHoraNormal, decimal cantidadHoras)
        => Math.Round(valorHoraNormal * Recargo * cantidadHoras, 2);
}