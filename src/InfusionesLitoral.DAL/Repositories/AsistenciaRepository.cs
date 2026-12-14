using InfusionesLitoral.DAL.Context;
using InfusionesLitoral.DAL.Interfaces;
using InfusionesLitoral.Entities.Models;
using Microsoft.EntityFrameworkCore;

namespace InfusionesLitoral.DAL.Repositories;

public class AsistenciaRepository : IAsistenciaRepository
{
    private readonly DbContextFactory _contextFactory;

    public AsistenciaRepository(DbContextFactory contextFactory)
    {
        _contextFactory = contextFactory;
    }

    public List<RegistroAsistencia> ObtenerPorPeriodo(int anio, int mes, int? empleadoId = null)
    {
        using var context = _contextFactory.CreateDbContext();

        var desde = new DateTime(anio, mes, 1);
        var hasta = desde.AddMonths(1);

        IQueryable<RegistroAsistencia> query = context.RegistrosAsistencia
            .AsNoTracking()
            .Include(r => r.Empleado)
                .ThenInclude(e => e!.Rol)
            .Where(r => r.Fecha >= desde && r.Fecha < hasta);

        if (empleadoId.HasValue)
            query = query.Where(r => r.EmpleadoId == empleadoId.Value);

        return query
            .OrderBy(r => r.Fecha)
            .ThenBy(r => r.EmpleadoId)
            .ToList();
    }

    public List<(int Anio, int Mes)> ObtenerPeriodosConDatos(int? empleadoId = null)
    {
        using var context = _contextFactory.CreateDbContext();

        IQueryable<RegistroAsistencia> query = context.RegistrosAsistencia.AsNoTracking();

        if (empleadoId.HasValue)
            query = query.Where(r => r.EmpleadoId == empleadoId.Value);

        return query
            .Select(r => new { r.Fecha.Year, r.Fecha.Month })
            .Distinct()
            .OrderByDescending(p => p.Year)
            .ThenByDescending(p => p.Month)
            .AsEnumerable()
            .Select(p => (p.Year, p.Month))
            .ToList();
    }

    public bool ExisteRegistro(int empleadoId, DateTime fecha)
    {
        using var context = _contextFactory.CreateDbContext();
        var dia = fecha.Date;

        return context.RegistrosAsistencia
            .AsNoTracking()
            .Any(r => r.EmpleadoId == empleadoId && r.Fecha == dia);
    }

    public void GuardarImportacion(List<Empleado> empleadosNuevos, List<RegistroAsistencia> registros)
    {
        using var context = _contextFactory.CreateDbContext();
        using var transaccion = context.Database.BeginTransaction();

        try
        {
            context.Empleados.AddRange(empleadosNuevos);
            context.SaveChanges();

            context.RegistrosAsistencia.AddRange(registros);
            context.SaveChanges();

            transaccion.Commit();
        }
        catch
        {
            transaccion.Rollback();
            throw;
        }
    }

    public List<RegistroAsistencia> ObtenerPorFecha(DateTime fecha)
    {
        using var context = _contextFactory.CreateDbContext();
        var dia = fecha.Date;

        return context.RegistrosAsistencia
            .AsNoTracking()
            .Where(r => r.Fecha == dia)
            .OrderBy(r => r.EmpleadoId)
            .ToList();
    }

    public void ActualizarCalculos(List<RegistroAsistencia> registros)
    {
        if (registros.Count == 0)
            return;

        using var context = _contextFactory.CreateDbContext();
        using var transaccion = context.Database.BeginTransaction();

        try
        {
            var ids = registros.Select(r => r.Id).ToList();
            var existentes = context.RegistrosAsistencia
                .Where(r => ids.Contains(r.Id))
                .ToDictionary(r => r.Id);

            foreach (var registro in registros)
            {
                if (existentes.TryGetValue(registro.Id, out var existente))
                {
                    existente.MinutosDemora = registro.MinutosDemora;
                    existente.HorasExtras = registro.HorasExtras;
                }
            }

            context.SaveChanges();
            transaccion.Commit();
        }
        catch
        {
            transaccion.Rollback();
            throw;
        }
    }
}