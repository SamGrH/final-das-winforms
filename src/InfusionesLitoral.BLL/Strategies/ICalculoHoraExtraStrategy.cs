using InfusionesLitoral.Entities.Enums;

namespace InfusionesLitoral.BLL.Strategies;

public interface ICalculoHoraExtraStrategy
{
    TipoDetalleLiquidacion TipoDetalle { get; }
    string Descripcion { get; }
    decimal CalcularCantidadHoras(TimeSpan horaEntrada, TimeSpan horaSalida);
    decimal Calcular(decimal valorHoraNormal, decimal cantidadHoras);
}