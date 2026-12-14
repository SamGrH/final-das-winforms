using InfusionesLitoral.DAL.Context;
using InfusionesLitoral.DAL.Interfaces;
using InfusionesLitoral.Entities.DTOs;
using InfusionesLitoral.Entities.Models;
using Microsoft.EntityFrameworkCore;

namespace InfusionesLitoral.DAL.Repositories;

public class EmpleadoRepository : IEmpleadoRepository
{
    private readonly DbContextFactory _contextFactory;

    public EmpleadoRepository(DbContextFactory contextFactory)
    {
        _contextFactory = contextFactory;
    }

    public List<Empleado> ObtenerTodos(bool soloActivos = false)
    {
        using var context = _contextFactory.CreateDbContext();

        IQueryable<Empleado> query = context.Empleados
            .AsNoTracking()
            .Include(e => e.Area)
            .Include(e => e.Rol);

        if (soloActivos)
            query = query.Where(e => e.Activo);

        return query
            .OrderBy(e => e.Apellido)
            .ThenBy(e => e.Nombre)
            .ToList();
    }

    public List<EmpleadoDto> ObtenerDtos(bool soloActivos = false)
    {
        using var context = _contextFactory.CreateDbContext();

        IQueryable<Empleado> query = context.Empleados.AsNoTracking();

        if (soloActivos)
            query = query.Where(e => e.Activo);

        return query
            .OrderBy(e => e.Apellido)
            .ThenBy(e => e.Nombre)
            .Select(e => new EmpleadoDto
            {
                Id = e.Id,
                Legajo = e.Legajo,
                Dni = e.Dni,
                Nombre = e.Nombre,
                Apellido = e.Apellido,
                FechaIngreso = e.FechaIngreso,
                AreaId = e.AreaId,
                AreaNombre = e.Area != null ? e.Area.Nombre : string.Empty,
                RolId = e.RolId,
                RolNombre = e.Rol != null ? e.Rol.Nombre : string.Empty,
                SueldoBase = e.Rol != null ? e.Rol.SueldoBase : 0m,
                Activo = e.Activo
            })
            .ToList();
    }

    public Empleado? ObtenerPorId(int id)
    {
        using var context = _contextFactory.CreateDbContext();

        return context.Empleados
            .AsNoTracking()
            .Include(e => e.Area)
            .Include(e => e.Rol)
            .FirstOrDefault(e => e.Id == id);
    }

    public Empleado? ObtenerPorLegajo(string legajo)
    {
        using var context = _contextFactory.CreateDbContext();
        var legajoNormalizado = legajo.Trim().ToLower();

        return context.Empleados
            .AsNoTracking()
            .Include(e => e.Area)
            .Include(e => e.Rol)
            .FirstOrDefault(e => e.Legajo.ToLower() == legajoNormalizado);
    }

    public bool ExisteLegajo(string legajo, int? excluirId = null)
    {
        using var context = _contextFactory.CreateDbContext();
        var legajoNormalizado = legajo.Trim().ToLower();

        return context.Empleados
            .AsNoTracking()
            .Any(e => e.Legajo.ToLower() == legajoNormalizado && (!excluirId.HasValue || e.Id != excluirId.Value));
    }

    public bool ExisteDni(string dni, int? excluirId = null)
    {
        using var context = _contextFactory.CreateDbContext();
        var dniNormalizado = dni.Trim().ToLower();

        return context.Empleados
            .AsNoTracking()
            .Any(e => e.Dni.ToLower() == dniNormalizado && (!excluirId.HasValue || e.Id != excluirId.Value));
    }

    public void Agregar(Empleado empleado)
    {
        using var context = _contextFactory.CreateDbContext();
        empleado.Area = null;
        empleado.Rol = null;
        empleado.FechaIngreso = empleado.FechaIngreso.Date;
        context.Empleados.Add(empleado);
        context.SaveChanges();
    }

    public void Actualizar(Empleado empleado)
    {
        using var context = _contextFactory.CreateDbContext();
        var existente = context.Empleados.Find(empleado.Id);
        if (existente is null) return;

        existente.Legajo = empleado.Legajo;
        existente.Dni = empleado.Dni;
        existente.Nombre = empleado.Nombre;
        existente.Apellido = empleado.Apellido;
        existente.FechaIngreso = empleado.FechaIngreso.Date;
        existente.AreaId = empleado.AreaId;
        existente.RolId = empleado.RolId;
        existente.Activo = empleado.Activo;

        context.SaveChanges();
    }

    public void Eliminar(int id)
    {
        using var context = _contextFactory.CreateDbContext();
        var existente = context.Empleados.Find(id);
        if (existente is null) return;

        existente.Activo = false;
        context.SaveChanges();
    }
}
