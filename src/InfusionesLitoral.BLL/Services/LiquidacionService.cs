using InfusionesLitoral.BLL.Builders;
using InfusionesLitoral.BLL.Strategies;
using InfusionesLitoral.DAL.Context;
using InfusionesLitoral.DAL.Interfaces;
using InfusionesLitoral.DAL.Repositories;
using InfusionesLitoral.Entities.Common;
using InfusionesLitoral.Entities.Models;

namespace InfusionesLitoral.BLL.Services;

public class LiquidacionService
{
    private readonly ILiquidacionRepository _liquidacionRepository;
    private readonly IEmpleadoRepository _empleadoRepository;
    private readonly IConceptoRepository _conceptoRepository;
    private readonly IFeriadoRepository _feriadoRepository;
    private readonly IAsistenciaRepository _asistenciaRepository;
    private readonly CalculoHoraExtraStrategyFactory _strategyFactory = new();

    public LiquidacionService()
        : this(
            new LiquidacionRepository(new DbContextFactory()),
            new EmpleadoRepository(new DbContextFactory()),
            new ConceptoRepository(new DbContextFactory()),
            new FeriadoRepository(new DbContextFactory()),
            new AsistenciaRepository(new DbContextFactory()))
    {
    }

    public LiquidacionService(
        ILiquidacionRepository liquidacionRepository,
        IEmpleadoRepository empleadoRepository,
        IConceptoRepository conceptoRepository,
        IFeriadoRepository feriadoRepository,
        IAsistenciaRepository asistenciaRepository)
    {
        _liquidacionRepository = liquidacionRepository;
        _empleadoRepository = empleadoRepository;
        _conceptoRepository = conceptoRepository;
        _feriadoRepository = feriadoRepository;
        _asistenciaRepository = asistenciaRepository;
    }

    public Result<List<Liquidacion>> ProcesarLiquidacion(int anio, int mes)
    {
        if (mes < 1 || mes > 12)
            return Result.Fail<List<Liquidacion>>("El mes debe estar entre 1 y 12.");

        if (anio < 2000 || new DateTime(anio, mes, 1) > DateTime.Today)
            return Result.Fail<List<Liquidacion>>("No se puede liquidar un período futuro o inválido.");

        var finDelPeriodo = new DateTime(anio, mes, DateTime.DaysInMonth(anio, mes));

        var empleados = _empleadoRepository.ObtenerTodos(soloActivos: true)
            .Where(e => e.FechaIngreso.Date <= finDelPeriodo)
            .ToList();

        if (empleados.Count == 0)
            return Result.Fail<List<Liquidacion>>("No hay empleados activos para liquidar en ese período.");

        var yaLiquidados = empleados
            .Where(e => _liquidacionRepository.ExisteLiquidacion(e.Id, anio, mes))
            .Select(e => e.NombreCompleto)
            .ToList();

        if (yaLiquidados.Count > 0)
            return Result.Fail<List<Liquidacion>>(
                $"El período {mes:00}/{anio} ya fue liquidado para: {string.Join(", ", yaLiquidados)}.");

        var conceptos = _conceptoRepository.ObtenerTodos(soloActivos: true);
        var feriados = _feriadoRepository.ObtenerTodos()
            .Select(f => f.Fecha.Date)
            .ToHashSet();
        var asistenciasPorEmpleado = _asistenciaRepository.ObtenerPorPeriodo(anio, mes)
            .ToLookup(r => r.EmpleadoId);

        var liquidaciones = new List<Liquidacion>();

        foreach (var empleado in empleados)
        {
            if (empleado.SueldoBase <= 0)
                return Result.Fail<List<Liquidacion>>(
                    $"El empleado {empleado} no tiene un rol con sueldo base válido.");

            var registros = asistenciasPorEmpleado[empleado.Id].ToList();

            var liquidacion = new LiquidacionBuilder(empleado.Id, anio, mes)
                .ConSueldoBase(empleado.SueldoBase)
                .AgregarAdicionales(conceptos)
                .AgregarHorasExtras(registros, feriados, _strategyFactory)
                .AgregarDeducciones(conceptos)
                .AgregarDescuentosPorDemora(registros)
                .Build();

            liquidaciones.Add(liquidacion);
        }

        try
        {
            _liquidacionRepository.GuardarLiquidaciones(liquidaciones);
        }
        catch (Exception ex)
        {
            return Result.Fail<List<Liquidacion>>(
                $"No se pudo guardar la liquidación y no se registró ningún recibo del período. Detalle: {ex.Message}");
        }

        return Result.Ok(liquidaciones);
    }

    public List<Liquidacion> ObtenerPorPeriodo(int anio, int mes)
        => _liquidacionRepository.ObtenerPorPeriodo(anio, mes);

    public Liquidacion? ObtenerPorId(int id)
        => _liquidacionRepository.ObtenerPorId(id);
}
