using InfusionesLitoral.BLL.Validators;
using InfusionesLitoral.DAL.Context;
using InfusionesLitoral.DAL.Interfaces;
using InfusionesLitoral.DAL.Repositories;
using InfusionesLitoral.Entities.Common;
using InfusionesLitoral.Entities.Models;

namespace InfusionesLitoral.BLL.Services;

public class AreaService
{
    private readonly IAreaRepository _areaRepository;

    public AreaService()
        : this(new AreaRepository(new DbContextFactory()))
    {
    }

    public AreaService(IAreaRepository areaRepository)
    {
        _areaRepository = areaRepository;
    }

    public List<Area> ObtenerTodas(bool soloActivas = false)
        => _areaRepository.ObtenerTodas(soloActivas);

    public Area? ObtenerPorId(int id)
        => _areaRepository.ObtenerPorId(id);

    public Result<Area> Crear(Area area)
    {
        var validacion = DomainValidator.ValidarArea(area);
        if (validacion.IsFailure)
            return Result.Fail<Area>(validacion.Error ?? "Error de validación.");

        area.Nombre = area.Nombre.Trim();

        if (_areaRepository.ExisteNombre(area.Nombre))
            return Result.Fail<Area>($"Ya existe un área con el nombre '{area.Nombre}'.");

        _areaRepository.Agregar(area);
        return Result.Ok(area);
    }

    public Result Actualizar(Area area)
    {
        var validacion = DomainValidator.ValidarArea(area);
        if (validacion.IsFailure)
            return validacion;

        if (_areaRepository.ObtenerPorId(area.Id) is null)
            return Result.Fail("El área que intenta modificar no existe.");

        area.Nombre = area.Nombre.Trim();

        if (_areaRepository.ExisteNombre(area.Nombre, excluirId: area.Id))
            return Result.Fail($"Ya existe otra área con el nombre '{area.Nombre}'.");

        if (!area.Activo && _areaRepository.TieneDependenciasActivas(area.Id))
            return Result.Fail("No se puede desactivar el área porque tiene roles o empleados activos asociados.");

        _areaRepository.Actualizar(area);
        return Result.Ok();
    }

    public Result Eliminar(int id)
    {
        if (_areaRepository.ObtenerPorId(id) is null)
            return Result.Fail("El área que intenta dar de baja no existe.");

        if (_areaRepository.TieneDependenciasActivas(id))
            return Result.Fail("No se puede dar de baja el área porque tiene roles o empleados activos asociados.");

        _areaRepository.Eliminar(id);
        return Result.Ok();
    }
}
