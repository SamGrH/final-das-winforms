using InfusionesLitoral.BLL.Validators;
using InfusionesLitoral.DAL.Context;
using InfusionesLitoral.DAL.Interfaces;
using InfusionesLitoral.DAL.Repositories;
using InfusionesLitoral.Entities.Common;
using InfusionesLitoral.Entities.DTOs;
using InfusionesLitoral.Entities.Models;

namespace InfusionesLitoral.BLL.Services;

public class EmpleadoService
{
    private readonly IEmpleadoRepository _empleadoRepository;
    private readonly IAreaRepository _areaRepository;
    private readonly IRolRepository _rolRepository;

    public EmpleadoService()
        : this(
            new EmpleadoRepository(new DbContextFactory()),
            new AreaRepository(new DbContextFactory()),
            new RolRepository(new DbContextFactory()))
    {
    }

    public EmpleadoService(
        IEmpleadoRepository empleadoRepository,
        IAreaRepository areaRepository,
        IRolRepository rolRepository)
    {
        _empleadoRepository = empleadoRepository;
        _areaRepository = areaRepository;
        _rolRepository = rolRepository;
    }

    public List<Empleado> ObtenerTodos(bool soloActivos = false)
        => _empleadoRepository.ObtenerTodos(soloActivos);

    public List<EmpleadoDto> ObtenerDtos(bool soloActivos = false)
        => _empleadoRepository.ObtenerDtos(soloActivos);

    public Empleado? ObtenerPorId(int id)
        => _empleadoRepository.ObtenerPorId(id);

    public Empleado? ObtenerPorLegajo(string legajo)
        => _empleadoRepository.ObtenerPorLegajo(legajo);

    public Result<EmpleadoDto> Crear(EmpleadoDto dto)
    {
        if (dto is null)
            return Result.Fail<EmpleadoDto>("El empleado es obligatorio.");

        var entidad = new Empleado
        {
            Legajo = dto.Legajo,
            Dni = dto.Dni,
            Nombre = dto.Nombre,
            Apellido = dto.Apellido,
            FechaIngreso = dto.FechaIngreso,
            AreaId = dto.AreaId,
            RolId = dto.RolId,
            Activo = dto.Activo
        };

        var res = Crear(entidad);
        if (res.IsFailure || res.Value is null)
            return Result.Fail<EmpleadoDto>(res.Error ?? "Error al crear el empleado.");

        dto.Id = res.Value.Id;
        dto.Legajo = res.Value.Legajo;
        dto.Dni = res.Value.Dni;
        dto.Nombre = res.Value.Nombre;
        dto.Apellido = res.Value.Apellido;
        return Result.Ok(dto);
    }

    public Result Actualizar(EmpleadoDto dto)
    {
        if (dto is null)
            return Result.Fail("El empleado es obligatorio.");

        return Actualizar(new Empleado
        {
            Id = dto.Id,
            Legajo = dto.Legajo,
            Dni = dto.Dni,
            Nombre = dto.Nombre,
            Apellido = dto.Apellido,
            FechaIngreso = dto.FechaIngreso,
            AreaId = dto.AreaId,
            RolId = dto.RolId,
            Activo = dto.Activo
        });
    }

    public Result<Empleado> Crear(Empleado empleado)
    {
        var area = empleado is null ? null : _areaRepository.ObtenerPorId(empleado.AreaId);
        var rol = empleado is null ? null : _rolRepository.ObtenerPorId(empleado.RolId);

        var validacion = DomainValidator.ValidarEmpleado(empleado, area, rol);
        if (validacion.IsFailure)
            return Result.Fail<Empleado>(validacion.Error ?? "Error de validación.");

        NormalizarCampos(empleado!);

        if (_empleadoRepository.ExisteLegajo(empleado!.Legajo))
            return Result.Fail<Empleado>($"Ya existe un empleado con el legajo '{empleado.Legajo}'.");

        if (_empleadoRepository.ExisteDni(empleado.Dni))
            return Result.Fail<Empleado>($"Ya existe un empleado con el DNI '{empleado.Dni}'.");

        _empleadoRepository.Agregar(empleado);
        return Result.Ok(empleado);
    }

    public Result Actualizar(Empleado empleado)
    {
        var area = empleado is null ? null : _areaRepository.ObtenerPorId(empleado.AreaId);
        var rol = empleado is null ? null : _rolRepository.ObtenerPorId(empleado.RolId);

        var validacion = DomainValidator.ValidarEmpleado(empleado, area, rol);
        if (validacion.IsFailure)
            return validacion;

        var existente = _empleadoRepository.ObtenerPorId(empleado!.Id);
        if (existente is null)
            return Result.Fail("El empleado que intenta modificar no existe.");

        NormalizarCampos(empleado);

        if (!string.Equals(existente.Legajo, empleado.Legajo, StringComparison.OrdinalIgnoreCase))
            return Result.Fail("No se puede modificar el legajo de un empleado existente.");

        if (_empleadoRepository.ExisteLegajo(empleado.Legajo, excluirId: empleado.Id))
            return Result.Fail<Empleado>($"Ya existe otro empleado con el legajo '{empleado.Legajo}'.");

        if (_empleadoRepository.ExisteDni(empleado.Dni, excluirId: empleado.Id))
            return Result.Fail<Empleado>($"Ya existe otro empleado con el DNI '{empleado.Dni}'.");

        _empleadoRepository.Actualizar(empleado);
        return Result.Ok();
    }

    public Result Eliminar(int id)
    {
        if (_empleadoRepository.ObtenerPorId(id) is null)
            return Result.Fail("El empleado que intenta dar de baja no existe.");

        _empleadoRepository.Eliminar(id);
        return Result.Ok();
    }

    private static void NormalizarCampos(Empleado empleado)
    {
        empleado.Legajo = empleado.Legajo.Trim();
        empleado.Dni = empleado.Dni.Trim();
        empleado.Nombre = empleado.Nombre.Trim();
        empleado.Apellido = empleado.Apellido.Trim();
    }
}
