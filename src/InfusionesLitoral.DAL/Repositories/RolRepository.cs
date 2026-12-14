using InfusionesLitoral.DAL.Context;
using InfusionesLitoral.DAL.Interfaces;
using InfusionesLitoral.Entities.DTOs;
using InfusionesLitoral.Entities.Models;
using Microsoft.EntityFrameworkCore;

namespace InfusionesLitoral.DAL.Repositories;

public class RolRepository : IRolRepository
{
    private readonly DbContextFactory _contextFactory;

    public RolRepository(DbContextFactory contextFactory)
    {
        _contextFactory = contextFactory;
    }

    public List<Rol> ObtenerTodos(bool soloActivos = false)
    {
        using var context = _contextFactory.CreateDbContext();

        IQueryable<Rol> query = context.Roles
            .AsNoTracking()
            .Include(r => r.Area);

        if (soloActivos)
            query = query.Where(r => r.Activo);

        return query
            .OrderBy(r => r.Area!.Nombre)
            .ThenBy(r => r.Nombre)
            .ToList();
    }

    public List<Rol> ObtenerPorAreaId(int areaId, bool soloActivos = false)
    {
        using var context = _contextFactory.CreateDbContext();

        IQueryable<Rol> query = context.Roles
            .AsNoTracking()
            .Include(r => r.Area)
            .Where(r => r.AreaId == areaId);

        if (soloActivos)
            query = query.Where(r => r.Activo);

        return query
            .OrderBy(r => r.Nombre)
            .ToList();
    }

    public List<RolDto> ObtenerDtos(bool soloActivos = false)
    {
        using var context = _contextFactory.CreateDbContext();

        IQueryable<Rol> query = context.Roles.AsNoTracking();

        if (soloActivos)
            query = query.Where(r => r.Activo);

        return query
            .OrderBy(r => r.Area!.Nombre)
            .ThenBy(r => r.Nombre)
            .Select(r => new RolDto
            {
                Id = r.Id,
                AreaId = r.AreaId,
                AreaNombre = r.Area != null ? r.Area.Nombre : string.Empty,
                Nombre = r.Nombre,
                SueldoBase = r.SueldoBase,
                Activo = r.Activo
            })
            .ToList();
    }

    public List<RolDto> ObtenerDtosPorAreaId(int areaId, bool soloActivos = false)
    {
        using var context = _contextFactory.CreateDbContext();

        IQueryable<Rol> query = context.Roles
            .AsNoTracking()
            .Where(r => r.AreaId == areaId);

        if (soloActivos)
            query = query.Where(r => r.Activo);

        return query
            .OrderBy(r => r.Nombre)
            .Select(r => new RolDto
            {
                Id = r.Id,
                AreaId = r.AreaId,
                AreaNombre = r.Area != null ? r.Area.Nombre : string.Empty,
                Nombre = r.Nombre,
                SueldoBase = r.SueldoBase,
                Activo = r.Activo
            })
            .ToList();
    }

    public Rol? ObtenerPorId(int id)
    {
        using var context = _contextFactory.CreateDbContext();

        return context.Roles
            .AsNoTracking()
            .Include(r => r.Area)
            .FirstOrDefault(r => r.Id == id);
    }

    public bool ExisteNombreEnArea(int areaId, string nombre, int? excluirId = null)
    {
        using var context = _contextFactory.CreateDbContext();
        var nombreNormalizado = nombre.Trim().ToLower();

        return context.Roles
            .AsNoTracking()
            .Any(r => r.AreaId == areaId
                   && r.Nombre.ToLower() == nombreNormalizado
                   && (!excluirId.HasValue || r.Id != excluirId.Value));
    }

    public bool TieneEmpleadosActivos(int rolId)
    {
        using var context = _contextFactory.CreateDbContext();

        return context.Empleados
            .AsNoTracking()
            .Any(e => e.RolId == rolId && e.Activo);
    }

    public void Agregar(Rol rol)
    {
        using var context = _contextFactory.CreateDbContext();
        rol.Area = null;
        context.Roles.Add(rol);
        context.SaveChanges();
    }

    public void Actualizar(Rol rol)
    {
        using var context = _contextFactory.CreateDbContext();
        var existente = context.Roles.Find(rol.Id);
        if (existente is null) return;

        existente.AreaId = rol.AreaId;
        existente.Nombre = rol.Nombre;
        existente.SueldoBase = rol.SueldoBase;
        existente.Activo = rol.Activo;

        context.SaveChanges();
    }

    public void Eliminar(int id)
    {
        using var context = _contextFactory.CreateDbContext();
        var existente = context.Roles.Find(id);
        if (existente is null) return;

        existente.Activo = false;
        context.SaveChanges();
    }
}
