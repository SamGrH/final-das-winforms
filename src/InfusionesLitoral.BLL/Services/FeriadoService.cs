using InfusionesLitoral.DAL.Context;
using InfusionesLitoral.DAL.Interfaces;
using InfusionesLitoral.DAL.Repositories;
using InfusionesLitoral.Entities.Common;
using InfusionesLitoral.Entities.Models;

namespace InfusionesLitoral.BLL.Services;

public class FeriadoService
{
    private readonly IFeriadoRepository _feriadoRepository;

    public FeriadoService()
        : this(new FeriadoRepository(new DbContextFactory()))
    {
    }

    public FeriadoService(IFeriadoRepository feriadoRepository)
    {
        _feriadoRepository = feriadoRepository;
    }

    public List<Feriado> ObtenerTodos()
        => _feriadoRepository.ObtenerTodos();

    public Result<Feriado> Crear(Feriado feriado)
    {
        var validacion = Validar(feriado);
        if (validacion.IsFailure)
            return Result.Fail<Feriado>(validacion.Error ?? "Error de validación.");

        Normalizar(feriado);

        if (_feriadoRepository.ExisteFecha(feriado.Fecha))
            return Result.Fail<Feriado>($"Ya existe un feriado cargado el {feriado.Fecha:dd/MM/yyyy}.");

        _feriadoRepository.Agregar(feriado);
        return Result.Ok(feriado);
    }

    public Result Actualizar(Feriado feriado)
    {
        var validacion = Validar(feriado);
        if (validacion.IsFailure)
            return validacion;

        if (_feriadoRepository.ObtenerPorId(feriado.Id) is null)
            return Result.Fail("El feriado que intenta modificar no existe.");

        Normalizar(feriado);

        if (_feriadoRepository.ExisteFecha(feriado.Fecha, excluirId: feriado.Id))
            return Result.Fail($"Ya existe otro feriado cargado el {feriado.Fecha:dd/MM/yyyy}.");

        _feriadoRepository.Actualizar(feriado);
        return Result.Ok();
    }

    public Result Eliminar(int id)
    {
        if (_feriadoRepository.ObtenerPorId(id) is null)
            return Result.Fail("El feriado que intenta eliminar no existe.");

        _feriadoRepository.Eliminar(id);
        return Result.Ok();
    }

    private static void Normalizar(Feriado feriado)
    {
        feriado.Fecha = feriado.Fecha.Date;
        feriado.Descripcion = feriado.Descripcion.Trim();
    }

    private static Result Validar(Feriado? feriado)
    {
        if (feriado is null)
            return Result.Fail("El feriado es obligatorio.");

        if (feriado.Fecha == default)
            return Result.Fail("La fecha del feriado es obligatoria.");

        if (string.IsNullOrWhiteSpace(feriado.Descripcion))
            return Result.Fail("La descripción del feriado es obligatoria.");

        if (feriado.Descripcion.Trim().Length > 150)
            return Result.Fail("La descripción no puede superar los 150 caracteres.");

        return Result.Ok();
    }
}