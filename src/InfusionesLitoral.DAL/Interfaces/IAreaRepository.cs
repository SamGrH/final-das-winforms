using InfusionesLitoral.Entities.DTOs;
using InfusionesLitoral.Entities.Models;

namespace InfusionesLitoral.DAL.Interfaces;

public interface IAreaRepository
{
    List<Area> ObtenerTodas(bool soloActivas = false);
    List<AreaDto> ObtenerDtos(bool soloActivas = false);
    Area? ObtenerPorId(int id);
    bool ExisteNombre(string nombre, int? excluirId = null);
    bool TieneDependenciasActivas(int areaId);
    void Agregar(Area area);
    void Actualizar(Area area);
    void Eliminar(int id);
}