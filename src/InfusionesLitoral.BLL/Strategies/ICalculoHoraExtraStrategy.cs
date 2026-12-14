using InfusionesLitoral.Entities.Enums;

namespace InfusionesLitoral.BLL.Strategies;

public interface ICalculoHoraExtraStrategy
{
    TipoDetalleLiquidacion TipoDetalle { get; }
    string Descripcion { get; }
    decimal Calcular(decimal valorHoraNormal, decimal cantidadHoras);
}