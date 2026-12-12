using InfusionesLitoral.Entities.Models;
using Microsoft.EntityFrameworkCore;

namespace InfusionesLitoral.DAL.Context;

public class DatabaseInitializer
{
    private readonly DbContextFactory _contextFactory;

    public DatabaseInitializer(DbContextFactory contextFactory)
    {
        _contextFactory = contextFactory;
    }

    public void Initialize()
    {
        using var context = _contextFactory.CreateDbContext();
        context.Database.Migrate();
        SeedInicial(context);
    }

    private static void SeedInicial(InfusionesLitoralDbContext context)
    {
        if (!context.Areas.Any())
        {
            var areas = new List<Area>
            {
                new() { Nombre = "Producción", Activo = true },
                new() { Nombre = "Administración", Activo = true },
                new() { Nombre = "Logística", Activo = true },
                new() { Nombre = "Mantenimiento", Activo = true },
                new() { Nombre = "Control de calidad", Activo = true }
            };

            context.Areas.AddRange(areas);
            context.SaveChanges();
        }

        if (!context.Roles.Any())
        {
            var areasPorNombre = context.Areas.ToDictionary(a => a.Nombre, a => a.Id);

            var roles = new List<Rol>
            {
                new() { AreaId = areasPorNombre["Producción"], Nombre = "Operario", SueldoBase = 900_000m, Activo = true },
                new() { AreaId = areasPorNombre["Producción"], Nombre = "Supervisora", SueldoBase = 1_250_000m, Activo = true },
                new() { AreaId = areasPorNombre["Administración"], Nombre = "Analista", SueldoBase = 1_050_000m, Activo = true },
                new() { AreaId = areasPorNombre["Logística"], Nombre = "Operario", SueldoBase = 900_000m, Activo = true },
                new() { AreaId = areasPorNombre["Logística"], Nombre = "Supervisora", SueldoBase = 1_250_000m, Activo = true },
                new() { AreaId = areasPorNombre["Mantenimiento"], Nombre = "Técnico", SueldoBase = 1_100_000m, Activo = true },
                new() { AreaId = areasPorNombre["Control de calidad"], Nombre = "Inspectora", SueldoBase = 1_000_000m, Activo = true },
                new() { AreaId = areasPorNombre["Control de calidad"], Nombre = "Supervisora", SueldoBase = 1_250_000m, Activo = true }
            };

            context.Roles.AddRange(roles);
            context.SaveChanges();
        }
    }
}