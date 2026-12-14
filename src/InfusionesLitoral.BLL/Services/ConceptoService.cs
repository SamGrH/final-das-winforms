using InfusionesLitoral.DAL.Context;
using InfusionesLitoral.DAL.Interfaces;
using InfusionesLitoral.DAL.Repositories;
using InfusionesLitoral.Entities.Common;
using InfusionesLitoral.Entities.Enums;
using InfusionesLitoral.Entities.Models;

namespace InfusionesLitoral.BLL.Services;

public class ConceptoService
{
    private readonly IConceptoRepository _conceptoRepository;

    public ConceptoService()
        : this(new ConceptoRepository(new DbContextFactory()))
    {
    }

    public ConceptoService(IConceptoRepository conceptoRepository)
    {
        _conceptoRepository = conceptoRepository;
    }

    public List<ConceptoSalarial> ObtenerTodos(bool soloActivos = false)
        => _conceptoRepository.ObtenerTodos(soloActivos);

    public ConceptoSalarial? ObtenerPorId(int id)
        => _conceptoRepository.ObtenerPorId(id);

    public Result<ConceptoSalarial> Crear(ConceptoSalarial concepto)
    {
        var validacion = Validar(concepto);
        if (validacion.IsFailure)
            return Result.Fail<ConceptoSalarial>(validacion.Error ?? "Error de validación.");

        concepto.Nombre = concepto.Nombre.Trim();

        if (_conceptoRepository.ExisteNombre(concepto.Nombre))
            return Result.Fail<ConceptoSalarial>($"Ya existe un concepto con el nombre '{concepto.Nombre}'.");

        _conceptoRepository.Agregar(concepto);
        return Result.Ok(concepto);
    }

    public Result Actualizar(ConceptoSalarial concepto)
    {
        var validacion = Validar(concepto);
        if (validacion.IsFailure)
            return validacion;

        if (_conceptoRepository.ObtenerPorId(concepto.Id) is null)
            return Result.Fail("El concepto que intenta modificar no existe.");

        concepto.Nombre = concepto.Nombre.Trim();

        if (_conceptoRepository.ExisteNombre(concepto.Nombre, excluirId: concepto.Id))
            return Result.Fail($"Ya existe otro concepto con el nombre '{concepto.Nombre}'.");

        _conceptoRepository.Actualizar(concepto);
        return Result.Ok();
    }

    public Result Eliminar(int id)
    {
        var existente = _conceptoRepository.ObtenerPorId(id);
        if (existente is null)
            return Result.Fail("El concepto que intenta dar de baja no existe.");

        if (!existente.Activo)
            return Result.Fail("El concepto ya se encuentra dado de baja.");

        _conceptoRepository.Eliminar(id);
        return Result.Ok();
    }

    private static Result Validar(ConceptoSalarial? concepto)
    {
        if (concepto is null)
            return Result.Fail("El concepto es obligatorio.");

        if (string.IsNullOrWhiteSpace(concepto.Nombre))
            return Result.Fail("El nombre del concepto es obligatorio.");

        if (concepto.Nombre.Trim().Length > 100)
            return Result.Fail("El nombre del concepto no puede superar los 100 caracteres.");

        if (!Enum.IsDefined(concepto.Tipo))
            return Result.Fail("Debe indicar si el concepto es Adicional o Deducción.");

        if (!Enum.IsDefined(concepto.TipoCalculo))
            return Result.Fail("Debe indicar si el cálculo es Fijo o Porcentaje.");

        if (concepto.Valor <= 0)
            return Result.Fail("El valor debe ser mayor a cero.");

        if (concepto.TipoCalculo == TipoCalculoConcepto.Porcentaje && concepto.Valor > 100)
            return Result.Fail("Un porcentaje no puede superar el 100%.");

        return Result.Ok();
    }
}