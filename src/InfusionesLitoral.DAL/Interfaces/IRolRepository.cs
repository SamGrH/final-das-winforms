using InfusionesLitoral.Entities.DTOs;
using InfusionesLitoral.Entities.Models;

namespace InfusionesLitoral.DAL.Interfaces;

public interface IRolRepository
{
    List<Rol> ObtenerTodos(bool soloActivos = false);
    List<Rol> ObtenerPorAreaId(int areaId, bool soloActivos = false);
    List<RolDto> ObtenerDtos(bool soloActivos = false);
    List<RolDto> ObtenerDtosPorAreaId(int areaId, bool soloActivos = false);
    Rol? ObtenerPorId(int id);
    bool ExisteNombreEnArea(int areaId, string nombre, int? excluirId = null);
    bool TieneEmpleadosActivos(int rolId);
    void Agregar(Rol rol);
    void Actualizar(Rol rol);
    void Eliminar(int id);
}