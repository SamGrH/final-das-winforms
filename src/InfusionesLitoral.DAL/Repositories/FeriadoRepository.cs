using InfusionesLitoral.DAL.Context;
using InfusionesLitoral.DAL.Interfaces;
using InfusionesLitoral.Entities.Models;
using Microsoft.EntityFrameworkCore;

namespace InfusionesLitoral.DAL.Repositories;

public class FeriadoRepository : IFeriadoRepository
{
    private readonly DbContextFactory _contextFactory;

    public FeriadoRepository(DbContextFactory contextFactory)
    {
        _contextFactory = contextFactory;
    }

    public List<Feriado> ObtenerTodos()
    {
        using var context = _contextFactory.CreateDbContext();

        return context.Feriados
            .AsNoTracking()
            .OrderBy(f => f.Fecha)
            .ToList();
    }

    public Feriado? ObtenerPorId(int id)
    {
        using var context = _contextFactory.CreateDbContext();

        return context.Feriados
            .AsNoTracking()
            .FirstOrDefault(f => f.Id == id);
    }

    public bool ExisteFecha(DateTime fecha, int? excluirId = null)
    {
        using var context = _contextFactory.CreateDbContext();
        var dia = fecha.Date;

        return context.Feriados
            .AsNoTracking()
            .Any(f => f.Fecha.Date == dia
                   && (!excluirId.HasValue || f.Id != excluirId.Value));
    }

    public void Agregar(Feriado feriado)
    {
        using var context = _contextFactory.CreateDbContext();
        context.Feriados.Add(feriado);
        context.SaveChanges();
    }

    public void Actualizar(Feriado feriado)
    {
        using var context = _contextFactory.CreateDbContext();
        var existente = context.Feriados.Find(feriado.Id);
        if (existente is null) return;

        existente.Fecha = feriado.Fecha.Date;
        existente.Descripcion = feriado.Descripcion;

        context.SaveChanges();
    }

    public void Eliminar(int id)
    {
        using var context = _contextFactory.CreateDbContext();
        var existente = context.Feriados.Find(id);
        if (existente is null) return;

        context.Feriados.Remove(existente);
        context.SaveChanges();
    }
}