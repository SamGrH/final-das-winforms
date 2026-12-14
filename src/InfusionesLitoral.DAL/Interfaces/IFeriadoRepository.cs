using InfusionesLitoral.Entities.Models;

namespace InfusionesLitoral.DAL.Interfaces;

public interface IFeriadoRepository
{
    List<Feriado> ObtenerTodos();
    Feriado? ObtenerPorId(int id);
    bool ExisteFecha(DateTime fecha, int? excluirId = null);
    void Agregar(Feriado feriado);
    void Actualizar(Feriado feriado);
    void Eliminar(int id);
}