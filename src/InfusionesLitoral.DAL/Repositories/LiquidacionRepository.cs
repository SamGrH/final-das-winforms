using InfusionesLitoral.DAL.Context;
using InfusionesLitoral.DAL.Interfaces;
using InfusionesLitoral.Entities.Models;
using Microsoft.EntityFrameworkCore;

namespace InfusionesLitoral.DAL.Repositories;

public class LiquidacionRepository : ILiquidacionRepository
{
    private readonly DbContextFactory _contextFactory;

    public LiquidacionRepository(DbContextFactory contextFactory)
    {
        _contextFactory = contextFactory;
    }

    public bool ExisteLiquidacion(int empleadoId, int anio, int mes)
    {
        using var context = _contextFactory.CreateDbContext();

        return context.Liquidaciones
            .AsNoTracking()
            .Any(l => l.EmpleadoId == empleadoId && l.Anio == anio && l.Mes == mes);
    }

    public List<Liquidacion> ObtenerPorPeriodo(int anio, int mes)
    {
        using var context = _contextFactory.CreateDbContext();

        return context.Liquidaciones
            .AsNoTracking()
            .Include(l => l.Empleado)
            .Include(l => l.Detalles)
            .Where(l => l.Anio == anio && l.Mes == mes)
            .OrderBy(l => l.Empleado!.Apellido)
            .ThenBy(l => l.Empleado!.Nombre)
            .ToList();
    }

    public Liquidacion? ObtenerPorId(int id)
    {
        using var context = _contextFactory.CreateDbContext();

        return context.Liquidaciones
            .AsNoTracking()
            .Include(l => l.Empleado)
            .Include(l => l.Detalles)
            .FirstOrDefault(l => l.Id == id);
    }

    public void GuardarLiquidaciones(List<Liquidacion> liquidaciones)
    {
        using var context = _contextFactory.CreateDbContext();
        using var transaccion = context.Database.BeginTransaction();

        try
        {
            foreach (var liquidacion in liquidaciones)
                liquidacion.Empleado = null; // solo usamos EmpleadoId; evita que EF intente insertar el empleado

            context.Liquidaciones.AddRange(liquidaciones);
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