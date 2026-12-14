using InfusionesLitoral.DAL.Context;
using InfusionesLitoral.DAL.Interfaces;
using InfusionesLitoral.Entities.DTOs;
using InfusionesLitoral.Entities.Models;
using Microsoft.EntityFrameworkCore;

namespace InfusionesLitoral.DAL.Repositories;

public class AreaRepository : IAreaRepository
{
    private readonly DbContextFactory _contextFactory;

    public AreaRepository(DbContextFactory contextFactory)
    {
        _contextFactory = contextFactory;
    }

    public List<Area> ObtenerTodas(bool soloActivas = false)
    {
        using var context = _contextFactory.CreateDbContext();

        IQueryable<Area> query = context.Areas.AsNoTracking();

        if (soloActivas)
            query = query.Where(a => a.Activo);

        return query
            .OrderBy(a => a.Nombre)
            .ToList();
    }

    public List<AreaDto> ObtenerDtos(bool soloActivas = false)
    {
        using var context = _contextFactory.CreateDbContext();

        IQueryable<Area> query = context.Areas.AsNoTracking();

        if (soloActivas)
            query = query.Where(a => a.Activo);

        return query
            .OrderBy(a => a.Nombre)
            .Select(a => new AreaDto
            {
                Id = a.Id,
                Nombre = a.Nombre,
                Activo = a.Activo
            })
            .ToList();
    }
    public Area? ObtenerPorId(int id)
    {
        using var context = _contextFactory.CreateDbContext();

        return context.Areas
            .AsNoTracking()
            .FirstOrDefault(a => a.Id == id);
    }

    public bool ExisteNombre(string nombre, int? excluirId = null)
    {
        using var context = _contextFactory.CreateDbContext();
        var nombreNormalizado = nombre.Trim().ToLower();

        return context.Areas
            .AsNoTracking()
            .Any(a => a.Nombre.ToLower() == nombreNormalizado && (!excluirId.HasValue || a.Id != excluirId.Value));
    }
    public bool TieneDependenciasActivas(int areaId)
    {
        using var context = _contextFactory.CreateDbContext();

        return context.Roles.AsNoTracking().Any(r => r.AreaId == areaId && r.Activo)
            || context.Empleados.AsNoTracking().Any(e => e.AreaId == areaId && e.Activo);
    }

    public void Agregar(Area area)
    {
        using var context = _contextFactory.CreateDbContext();
        context.Areas.Add(area);
        context.SaveChanges();
    }

    public void Actualizar(Area area)
    {
        using var context = _contextFactory.CreateDbContext();
        var existente = context.Areas.Find(area.Id);
        if (existente is null) return;

        existente.Nombre = area.Nombre;
        existente.Activo = area.Activo;

        context.SaveChanges();
    }

    public void Eliminar(int id)
    {
        using var context = _contextFactory.CreateDbContext();
        var existente = context.Areas.Find(id);
        if (existente is null) return;

        existente.Activo = false;
        context.SaveChanges();
    }
}
