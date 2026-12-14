using InfusionesLitoral.BLL.Validators;
using InfusionesLitoral.DAL.Context;
using InfusionesLitoral.DAL.Interfaces;
using InfusionesLitoral.DAL.Repositories;
using InfusionesLitoral.Entities.Common;
using InfusionesLitoral.Entities.DTOs;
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

    public List<AreaDto> ObtenerDtos(bool soloActivas = false)
        => _areaRepository.ObtenerDtos(soloActivas);

    public Area? ObtenerPorId(int id)
        => _areaRepository.ObtenerPorId(id);

    public Result<AreaDto> Crear(AreaDto dto)
    {
        if (dto is null)
            return Result.Fail<AreaDto>("El área es obligatoria.");

        var entidad = new Area
        {
            Nombre = dto.Nombre,
            Activo = dto.Activo
        };

        var res = Crear(entidad);
        if (res.IsFailure || res.Value is null)
            return Result.Fail<AreaDto>(res.Error ?? "Error al crear el área.");

        dto.Id = res.Value.Id;
        dto.Nombre = res.Value.Nombre;
        return Result.Ok(dto);
    }

    public Result Actualizar(AreaDto dto)
    {
        if (dto is null)
            return Result.Fail("El área es obligatoria.");

        return Actualizar(new Area
        {
            Id = dto.Id,
            Nombre = dto.Nombre,
            Activo = dto.Activo
        });
    }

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
        var existente = _areaRepository.ObtenerPorId(id);
        if (existente is null)
            return Result.Fail("El área que intenta dar de baja no existe.");

        if (!existente.Activo)
            return Result.Fail("El área ya se encuentra dada de baja.");

        if (_areaRepository.TieneDependenciasActivas(id))
            return Result.Fail("No se puede dar de baja el área porque tiene roles o empleados activos asociados.");

        _areaRepository.Eliminar(id);
        return Result.Ok();
    }
}
