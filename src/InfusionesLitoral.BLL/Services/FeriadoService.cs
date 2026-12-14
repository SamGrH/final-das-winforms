using InfusionesLitoral.DAL.Context;
using InfusionesLitoral.DAL.Interfaces;
using InfusionesLitoral.DAL.Repositories;
using InfusionesLitoral.Entities.Common;
using InfusionesLitoral.Entities.Models;

namespace InfusionesLitoral.BLL.Services;

public class FeriadoService
{
    private readonly IFeriadoRepository _feriadoRepository;
    private readonly IAsistenciaRepository _asistenciaRepository;

    public FeriadoService()
    {
        var factory = new DbContextFactory();
        _feriadoRepository = new FeriadoRepository(factory);
        _asistenciaRepository = new AsistenciaRepository(factory);
    }

    public FeriadoService(IFeriadoRepository feriadoRepository, IAsistenciaRepository asistenciaRepository)
    {
        _feriadoRepository = feriadoRepository;
        _asistenciaRepository = asistenciaRepository;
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
        RecalcularAsistenciasPorFecha(feriado.Fecha);
        return Result.Ok(feriado);
    }

    public Result Actualizar(Feriado feriado)
    {
        var validacion = Validar(feriado);
        if (validacion.IsFailure)
            return validacion;

        var existente = _feriadoRepository.ObtenerPorId(feriado.Id);
        if (existente is null)
            return Result.Fail("El feriado que intenta modificar no existe.");

        Normalizar(feriado);

        if (_feriadoRepository.ExisteFecha(feriado.Fecha, excluirId: feriado.Id))
            return Result.Fail($"Ya existe otro feriado cargado el {feriado.Fecha:dd/MM/yyyy}.");

        _feriadoRepository.Actualizar(feriado);
        RecalcularAsistenciasPorFecha(existente.Fecha);
        if (existente.Fecha.Date != feriado.Fecha.Date)
            RecalcularAsistenciasPorFecha(feriado.Fecha);

        return Result.Ok();
    }

    public Result Eliminar(int id)
    {
        var existente = _feriadoRepository.ObtenerPorId(id);
        if (existente is null)
            return Result.Fail("El feriado que intenta eliminar no existe.");

        _feriadoRepository.Eliminar(id);
        RecalcularAsistenciasPorFecha(existente.Fecha);
        return Result.Ok();
    }

    private void RecalcularAsistenciasPorFecha(DateTime fecha)
    {
        var registros = _asistenciaRepository.ObtenerPorFecha(fecha);
        if (registros.Count == 0)
            return;

        var feriados = _feriadoRepository.ObtenerTodos()
            .Select(f => f.Fecha.Date)
            .ToHashSet();

        foreach (var registro in registros)
        {
            registro.MinutosDemora = CalculadoraAsistencia.CalcularMinutosDemora(
                registro.Fecha, registro.HoraEntrada, feriados);
            registro.HorasExtras = CalculadoraAsistencia.CalcularHorasExtras(
                registro.Fecha, registro.HoraEntrada, registro.HoraSalida, feriados);
        }

        _asistenciaRepository.ActualizarCalculos(registros);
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