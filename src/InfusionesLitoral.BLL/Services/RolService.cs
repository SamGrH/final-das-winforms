using InfusionesLitoral.BLL.Validators;
using InfusionesLitoral.DAL.Context;
using InfusionesLitoral.DAL.Interfaces;
using InfusionesLitoral.DAL.Repositories;
using InfusionesLitoral.Entities.Common;
using InfusionesLitoral.Entities.DTOs;
using InfusionesLitoral.Entities.Models;

namespace InfusionesLitoral.BLL.Services;

public class RolService
{
    private readonly IRolRepository _rolRepository;
    private readonly IAreaRepository _areaRepository;

    public RolService()
        : this(
            new RolRepository(new DbContextFactory()),
            new AreaRepository(new DbContextFactory()))
    {
    }

    public RolService(IRolRepository rolRepository, IAreaRepository areaRepository)
    {
        _rolRepository = rolRepository;
        _areaRepository = areaRepository;
    }

    public List<Rol> ObtenerTodos(bool soloActivos = false)
        => _rolRepository.ObtenerTodos(soloActivos);

    public List<Rol> ObtenerPorAreaId(int areaId, bool soloActivos = false)
        => _rolRepository.ObtenerPorAreaId(areaId, soloActivos);

    public List<RolDto> ObtenerDtos(bool soloActivos = false)
        => _rolRepository.ObtenerDtos(soloActivos);

    public List<RolDto> ObtenerDtosPorAreaId(int areaId, bool soloActivos = false)
        => _rolRepository.ObtenerDtosPorAreaId(areaId, soloActivos);

    public Rol? ObtenerPorId(int id)
        => _rolRepository.ObtenerPorId(id);

    public Result<RolDto> Crear(RolDto dto)
    {
        if (dto is null)
            return Result.Fail<RolDto>("El rol es obligatorio.");

        var entidad = new Rol
        {
            AreaId = dto.AreaId,
            Nombre = dto.Nombre,
            SueldoBase = dto.SueldoBase,
            Activo = dto.Activo
        };

        var res = Crear(entidad);
        if (res.IsFailure || res.Value is null)
            return Result.Fail<RolDto>(res.Error ?? "Error al crear el rol.");

        dto.Id = res.Value.Id;
        dto.Nombre = res.Value.Nombre;
        return Result.Ok(dto);
    }

    public Result Actualizar(RolDto dto)
    {
        if (dto is null)
            return Result.Fail("El rol es obligatorio.");

        return Actualizar(new Rol
        {
            Id = dto.Id,
            AreaId = dto.AreaId,
            Nombre = dto.Nombre,
            SueldoBase = dto.SueldoBase,
            Activo = dto.Activo
        });
    }

    public Result<Rol> Crear(Rol rol)
    {
        var area = rol is null ? null : _areaRepository.ObtenerPorId(rol.AreaId);
        var validacion = DomainValidator.ValidarRol(rol, area);
        if (validacion.IsFailure)
            return Result.Fail<Rol>(validacion.Error ?? "Error de validación.");

        rol!.Nombre = rol.Nombre.Trim();

        if (_rolRepository.ExisteNombreEnArea(rol.AreaId, rol.Nombre))
            return Result.Fail<Rol>($"Ya existe el rol '{rol.Nombre}' en el área seleccionada.");

        _rolRepository.Agregar(rol);
        return Result.Ok(rol);
    }

    public Result Actualizar(Rol rol)
    {
        var area = rol is null ? null : _areaRepository.ObtenerPorId(rol.AreaId);
        var validacion = DomainValidator.ValidarRol(rol, area);
        if (validacion.IsFailure)
            return validacion;

        var existente = _rolRepository.ObtenerPorId(rol!.Id);
        if (existente is null)
            return Result.Fail("El rol que intenta modificar no existe.");

        rol.Nombre = rol.Nombre.Trim();

        if (_rolRepository.ExisteNombreEnArea(rol.AreaId, rol.Nombre, excluirId: rol.Id))
            return Result.Fail($"Ya existe otro rol '{rol.Nombre}' en el área seleccionada.");

        if (existente.AreaId != rol.AreaId)
            return Result.Fail("No se puede cambiar el área de un rol existente.");

        if (!rol.Activo && _rolRepository.TieneEmpleadosActivos(rol.Id))
            return Result.Fail("No se puede desactivar el rol porque tiene empleados activos asociados.");

        _rolRepository.Actualizar(rol);
        return Result.Ok();
    }

    public Result Eliminar(int id)
    {
        var existente = _rolRepository.ObtenerPorId(id);
        if (existente is null)
            return Result.Fail("El rol que intenta dar de baja no existe.");

        if (!existente.Activo)
            return Result.Fail("El rol ya se encuentra dado de baja.");

        if (_rolRepository.TieneEmpleadosActivos(id))
            return Result.Fail("No se puede dar de baja el rol porque tiene empleados activos asociados.");

        _rolRepository.Eliminar(id);
        return Result.Ok();
    }
}
