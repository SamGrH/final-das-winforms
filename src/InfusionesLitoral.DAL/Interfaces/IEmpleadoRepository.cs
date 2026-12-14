using InfusionesLitoral.Entities.DTOs;
using InfusionesLitoral.Entities.Models;

namespace InfusionesLitoral.DAL.Interfaces;

public interface IEmpleadoRepository
{
    List<Empleado> ObtenerTodos(bool soloActivos = false);
    List<EmpleadoDto> ObtenerDtos(bool soloActivos = false);
    Empleado? ObtenerPorId(int id);
    Empleado? ObtenerPorLegajo(string legajo);
    bool ExisteLegajo(string legajo, int? excluirId = null);
    bool ExisteDni(string dni, int? excluirId = null);
    void Agregar(Empleado empleado);
    void Actualizar(Empleado empleado);
    void Eliminar(int id);
}