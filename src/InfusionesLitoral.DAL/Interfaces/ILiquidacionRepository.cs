using InfusionesLitoral.Entities.Models;

namespace InfusionesLitoral.DAL.Interfaces;

public interface ILiquidacionRepository
{
    bool ExisteLiquidacion(int empleadoId, int anio, int mes);
    List<Liquidacion> ObtenerPorPeriodo(int anio, int mes);
    Liquidacion? ObtenerPorId(int id);
    void GuardarLiquidaciones(List<Liquidacion> liquidaciones);
}