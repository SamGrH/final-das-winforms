using InfusionesLitoral.BLL.Builders;
using InfusionesLitoral.BLL.Strategies;
using InfusionesLitoral.DAL.Context;
using InfusionesLitoral.DAL.Interfaces;
using InfusionesLitoral.DAL.Repositories;
using InfusionesLitoral.Entities.Common;
using InfusionesLitoral.Entities.DTOs;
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
    {
        var factory = new DbContextFactory();
        _liquidacionRepository = new LiquidacionRepository(factory);
        _empleadoRepository = new EmpleadoRepository(factory);
        _conceptoRepository = new ConceptoRepository(factory);
        _feriadoRepository = new FeriadoRepository(factory);
        _asistenciaRepository = new AsistenciaRepository(factory);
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

    public EstadoPeriodoLiquidacionDto ObtenerEstadoPeriodo(int anio, int mes)
    {
        if (mes < 1 || mes > 12 || anio < 2000 || anio > 2100 || new DateTime(anio, mes, 1) > DateTime.Today)
            return new EstadoPeriodoLiquidacionDto { EsPeriodoFuturo = true };

        var finDelPeriodo = new DateTime(anio, mes, DateTime.DaysInMonth(anio, mes));

        var empleadosActivos = _empleadoRepository.ObtenerTodos(soloActivos: true)
            .Where(e => e.FechaIngreso.Date <= finDelPeriodo)
            .ToList();

        var liquidacionesExistentes = _liquidacionRepository.ObtenerPorPeriodo(anio, mes);
        var yaLiquidadosIds = liquidacionesExistentes.Select(l => l.EmpleadoId).ToHashSet();

        return new EstadoPeriodoLiquidacionDto
        {
            EsPeriodoFuturo = false,
            EmpleadosActivosEnPeriodo = empleadosActivos.Count,
            EmpleadosYaLiquidados = liquidacionesExistentes.Count,
            EmpleadosPendientes = empleadosActivos.Count(e => !yaLiquidadosIds.Contains(e.Id)),
            CantidadAsistencias = _asistenciaRepository.ObtenerPorPeriodo(anio, mes).Count
        };
    }

    public Result<List<Liquidacion>> ProcesarLiquidacion(int anio, int mes)
    {
        if (mes < 1 || mes > 12)
            return Result.Fail<List<Liquidacion>>("El mes debe estar entre 1 y 12.");

        if (anio < 2000 || anio > 2100 || new DateTime(anio, mes, 1) > DateTime.Today)
            return Result.Fail<List<Liquidacion>>("No se puede liquidar un período futuro o inválido.");

        var finDelPeriodo = new DateTime(anio, mes, DateTime.DaysInMonth(anio, mes));

        var empleados = _empleadoRepository.ObtenerTodos(soloActivos: true)
            .Where(e => e.FechaIngreso.Date <= finDelPeriodo)
            .ToList();

        if (empleados.Count == 0)
            return Result.Fail<List<Liquidacion>>("No hay empleados activos para liquidar en ese período.");

        var yaLiquidadosIds = _liquidacionRepository.ObtenerPorPeriodo(anio, mes)
            .Select(l => l.EmpleadoId)
            .ToHashSet();

        var pendientes = empleados
            .Where(e => !yaLiquidadosIds.Contains(e.Id))
            .ToList();

        if (pendientes.Count == 0)
            return Result.Fail<List<Liquidacion>>(
                $"Todos los empleados activos del período {mes:00}/{anio} ya fueron liquidados.");

        var conceptos = _conceptoRepository.ObtenerTodos(soloActivos: true);
        var feriados = _feriadoRepository.ObtenerTodos()
            .Select(f => f.Fecha.Date)
            .ToHashSet();
        var asistenciasPeriodo = _asistenciaRepository.ObtenerPorPeriodo(anio, mes);
        if (asistenciasPeriodo.Count == 0)
            return Result.Fail<List<Liquidacion>>(
                $"No se puede liquidar {mes:00}/{anio} porque no hay registros de asistencia importados para ese período. Importá primero el Excel en el módulo Asistencia.");

        var asistenciasPorEmpleado = asistenciasPeriodo.ToLookup(r => r.EmpleadoId);

        var liquidaciones = new List<Liquidacion>();

        foreach (var empleado in pendientes)
        {
            if (empleado.SueldoBase <= 0)
                return Result.Fail<List<Liquidacion>>(
                    $"El empleado {empleado.NombreCompleto} no tiene un rol con sueldo base válido.");

            var registros = asistenciasPorEmpleado[empleado.Id].ToList();

            var liquidacion = new LiquidacionBuilder(empleado.Id, anio, mes)
                .ConSueldoBase(empleado.SueldoBase)
                .AgregarAdicionales(conceptos)
                .AgregarHorasExtras(registros, feriados, _strategyFactory)
                .AgregarDeducciones(conceptos)
                .AgregarDescuentosPorDemora(registros, feriados)
                .Build();

            if (liquidacion.SueldoNeto < 0)
                return Result.Fail<List<Liquidacion>>(
                    $"El sueldo neto de {empleado.NombreCompleto} resultó negativo ({liquidacion.SueldoNeto:C2}). Revisá las deducciones activas.");

            liquidaciones.Add(liquidacion);
        }

        _liquidacionRepository.GuardarLiquidaciones(liquidaciones);

        return Result.Ok(liquidaciones);
    }

    public List<Liquidacion> ObtenerPorPeriodo(int anio, int mes)
        => _liquidacionRepository.ObtenerPorPeriodo(anio, mes);

    public Liquidacion? ObtenerPorId(int id)
        => _liquidacionRepository.ObtenerPorId(id);

    public List<(int Anio, int Mes)> ObtenerPeriodosConAsistencia()
        => _asistenciaRepository.ObtenerPeriodosConDatos();
}
