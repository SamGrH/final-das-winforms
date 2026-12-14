using InfusionesLitoral.DAL.Context;
using InfusionesLitoral.DAL.Interfaces;
using InfusionesLitoral.Entities.Models;
using Microsoft.EntityFrameworkCore;

namespace InfusionesLitoral.DAL.Repositories;

public class ConceptoRepository : IConceptoRepository
{
    private readonly DbContextFactory _contextFactory;

    public ConceptoRepository(DbContextFactory contextFactory)
    {
        _contextFactory = contextFactory;
    }

    public List<ConceptoSalarial> ObtenerTodos(bool soloActivos = false)
    {
        using var context = _contextFactory.CreateDbContext();

        IQueryable<ConceptoSalarial> query = context.ConceptosSalariales.AsNoTracking();

        if (soloActivos)
            query = query.Where(c => c.Activo);

        return query
            .OrderBy(c => c.Tipo)
            .ThenBy(c => c.Nombre)
            .ToList();
    }

    public ConceptoSalarial? ObtenerPorId(int id)
    {
        using var context = _contextFactory.CreateDbContext();

        return context.ConceptosSalariales
            .AsNoTracking()
            .FirstOrDefault(c => c.Id == id);
    }

    public bool ExisteNombre(string nombre, int? excluirId = null)
    {
        using var context = _contextFactory.CreateDbContext();
        var nombreNormalizado = nombre.Trim().ToLower();

        return context.ConceptosSalariales
            .AsNoTracking()
            .Any(c => c.Nombre.ToLower() == nombreNormalizado
                   && (!excluirId.HasValue || c.Id != excluirId.Value));
    }

    public void Agregar(ConceptoSalarial concepto)
    {
        using var context = _contextFactory.CreateDbContext();
        context.ConceptosSalariales.Add(concepto);
        context.SaveChanges();
    }

    public void Actualizar(ConceptoSalarial concepto)
    {
        using var context = _contextFactory.CreateDbContext();
        var existente = context.ConceptosSalariales.Find(concepto.Id);
        if (existente is null) return;

        existente.Nombre = concepto.Nombre;
        existente.Tipo = concepto.Tipo;
        existente.TipoCalculo = concepto.TipoCalculo;
        existente.Valor = concepto.Valor;
        existente.Activo = concepto.Activo;

        context.SaveChanges();
    }

    public void Eliminar(int id)
    {
        using var context = _contextFactory.CreateDbContext();
        var existente = context.ConceptosSalariales.Find(id);
        if (existente is null) return;

        existente.Activo = false;
        context.SaveChanges();
    }
}