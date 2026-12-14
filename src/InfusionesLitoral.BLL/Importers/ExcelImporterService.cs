using System.Globalization;
using ClosedXML.Excel;
using InfusionesLitoral.BLL.Services;
using InfusionesLitoral.BLL.Validators;
using InfusionesLitoral.DAL.Context;
using InfusionesLitoral.DAL.Interfaces;
using InfusionesLitoral.DAL.Repositories;
using InfusionesLitoral.Entities.Common;
using InfusionesLitoral.Entities.DTOs;
using InfusionesLitoral.Entities.Models;

namespace InfusionesLitoral.BLL.Importers;

public class ExcelImporterService
{
    private const string HojaEmpleados = "Empleados";
    private const string HojaIngreso = "Ingreso";

    private static readonly CultureInfo CulturaAr = new("es-AR");

    private readonly IEmpleadoRepository _empleadoRepository;
    private readonly IAreaRepository _areaRepository;
    private readonly IRolRepository _rolRepository;
    private readonly IAsistenciaRepository _asistenciaRepository;
    private readonly IFeriadoRepository _feriadoRepository;

    public ExcelImporterService()
    {
        var factory = new DbContextFactory();
        _empleadoRepository = new EmpleadoRepository(factory);
        _areaRepository = new AreaRepository(factory);
        _rolRepository = new RolRepository(factory);
        _asistenciaRepository = new AsistenciaRepository(factory);
        _feriadoRepository = new FeriadoRepository(factory);
    }

    public ExcelImporterService(
        IEmpleadoRepository empleadoRepository,
        IAreaRepository areaRepository,
        IRolRepository rolRepository,
        IAsistenciaRepository asistenciaRepository,
        IFeriadoRepository feriadoRepository)
    {
        _empleadoRepository = empleadoRepository;
        _areaRepository = areaRepository;
        _rolRepository = rolRepository;
        _asistenciaRepository = asistenciaRepository;
        _feriadoRepository = feriadoRepository;
    }

    public Result<ImportacionResultado> Importar(string rutaArchivo)
    {
        if (string.IsNullOrWhiteSpace(rutaArchivo) || !File.Exists(rutaArchivo))
            return Result.Fail<ImportacionResultado>("No se encontró el archivo seleccionado.");

        XLWorkbook libro;
        try
        {
            libro = new XLWorkbook(rutaArchivo);
        }
        catch (IOException)
        {
            return Result.Fail<ImportacionResultado>("No se pudo abrir el archivo. Si está abierto en Excel, cerralo y probá de nuevo.");
        }
        catch (Exception ex) when (ex is InvalidDataException or FileFormatException or FormatException or ArgumentException
                                   || ex.GetType().Name.Contains("OpenXml", StringComparison.OrdinalIgnoreCase))
        {
            return Result.Fail<ImportacionResultado>(
                "El archivo seleccionado no es un libro de Excel (.xlsx) válido o está dañado.");
        }

        using (libro)
        {
            if (!libro.TryGetWorksheet(HojaEmpleados, out var hojaEmpleados))
                return Result.Fail<ImportacionResultado>($"El archivo no tiene la hoja '{HojaEmpleados}'.");

            if (!libro.TryGetWorksheet(HojaIngreso, out var hojaIngreso))
                return Result.Fail<ImportacionResultado>($"El archivo no tiene la hoja '{HojaIngreso}'.");

            var resultado = new ImportacionResultado();

            // Legajo -> Empleado (los que ya están en la BD + los nuevos del Excel)
            var empleadosPorLegajo = _empleadoRepository.ObtenerTodos()
                .ToDictionary(e => e.Legajo.Trim(), StringComparer.OrdinalIgnoreCase);

            var feriados = _feriadoRepository.ObtenerTodos()
                .Select(f => f.Fecha.Date)
                .ToHashSet();

            var empleadosNuevos = LeerEmpleados(hojaEmpleados, empleadosPorLegajo, resultado);
            var registros = LeerAsistencias(hojaIngreso, empleadosPorLegajo, feriados, resultado);

            if (empleadosNuevos.Count == 0 && registros.Count == 0)
            {
                resultado.Advertencias.Add("No había datos nuevos para importar.");
                return Result.Ok(resultado);
            }

            _asistenciaRepository.GuardarImportacion(empleadosNuevos, registros);

            resultado.EmpleadosCreados = empleadosNuevos.Count;
            resultado.RegistrosImportados = registros.Count;
            return Result.Ok(resultado);
        }
    }

    private List<Empleado> LeerEmpleados(
        IXLWorksheet hoja,
        Dictionary<string, Empleado> empleadosPorLegajo,
        ImportacionResultado resultado)
    {
        var areas = _areaRepository.ObtenerTodas(soloActivas: true);
        var roles = _rolRepository.ObtenerTodos(soloActivos: true);
        var nuevos = new List<Empleado>();

        foreach (var fila in hoja.RowsUsed().Skip(1)) // Skip(1) = saltear encabezados
        {
            int nro = fila.RowNumber();
            string legajo = fila.Cell(1).GetString().Trim();
            if (legajo.Length == 0) continue;

            if (empleadosPorLegajo.ContainsKey(legajo))
            {
                resultado.EmpleadosExistentes++;
                continue;
            }

            string dni = fila.Cell(2).GetString().Trim();
            string nombre = fila.Cell(3).GetString().Trim();
            string apellido = fila.Cell(4).GetString().Trim();
            DateTime? fechaIngreso = LeerFecha(fila.Cell(5));
            string nombreArea = fila.Cell(6).GetString().Trim();
            string nombreRol = fila.Cell(7).GetString().Trim();

            if (dni.Length == 0 || nombre.Length == 0 || apellido.Length == 0 || fechaIngreso is null)
            {
                resultado.Advertencias.Add($"Empleados, fila {nro}: faltan datos obligatorios o la fecha es inválida.");
                continue;
            }

            var area = areas.FirstOrDefault(a => a.Nombre.Equals(nombreArea, StringComparison.OrdinalIgnoreCase));
            if (area is null)
            {
                resultado.Advertencias.Add($"Empleados, fila {nro}: el área '{nombreArea}' no existe.");
                continue;
            }

            var rol = roles.FirstOrDefault(r => r.AreaId == area.Id
                                             && r.Nombre.Equals(nombreRol, StringComparison.OrdinalIgnoreCase));
            if (rol is null)
            {
                resultado.Advertencias.Add($"Empleados, fila {nro}: el rol '{nombreRol}' no existe en el área '{area.Nombre}'.");
                continue;
            }

            if (_empleadoRepository.ExisteDni(dni) || nuevos.Any(e => e.Dni.Equals(dni, StringComparison.OrdinalIgnoreCase)))
            {
                resultado.Advertencias.Add($"Empleados, fila {nro}: ya existe un empleado con DNI {dni}.");
                continue;
            }

            var empleado = new Empleado
            {
                Legajo = legajo,
                Dni = dni,
                Nombre = nombre,
                Apellido = apellido,
                FechaIngreso = fechaIngreso.Value,
                AreaId = area.Id,
                RolId = rol.Id,
                Activo = true
            };

            var validacion = DomainValidator.ValidarEmpleado(empleado, area, rol);
            if (validacion.IsFailure)
            {
                resultado.Advertencias.Add($"Empleados, fila {nro}: {validacion.Error}");
                continue;
            }

            nuevos.Add(empleado);
            empleadosPorLegajo[legajo] = empleado;
        }

        return nuevos;
    }

    private List<RegistroAsistencia> LeerAsistencias(
        IXLWorksheet hoja,
        Dictionary<string, Empleado> empleadosPorLegajo,
        IReadOnlySet<DateTime> feriados,
        ImportacionResultado resultado)
    {
        var registros = new List<RegistroAsistencia>();
        var vistos = new HashSet<(string Legajo, DateTime Fecha)>();

        foreach (var fila in hoja.RowsUsed().Skip(1))
        {
            int nro = fila.RowNumber();
            DateTime? fecha = LeerFecha(fila.Cell(1));
            string legajo = fila.Cell(2).GetString().Trim();
            TimeSpan? entrada = LeerHora(fila.Cell(3));
            TimeSpan? salida = LeerHora(fila.Cell(4));

            if (fecha is null || legajo.Length == 0 || entrada is null || salida is null)
            {
                resultado.Advertencias.Add($"Ingreso, fila {nro}: fecha, legajo u horarios inválidos.");
                continue;
            }

            if (!empleadosPorLegajo.TryGetValue(legajo, out var empleado))
            {
                resultado.Advertencias.Add($"Ingreso, fila {nro}: el legajo {legajo} no existe.");
                continue;
            }

            if (salida <= entrada)
            {
                resultado.Advertencias.Add($"Ingreso, fila {nro}: la salida debe ser posterior a la entrada.");
                continue;
            }

            bool repetidoEnArchivo = !vistos.Add((empleado.Legajo.ToUpperInvariant(), fecha.Value));
            bool yaEnBase = empleado.Id > 0 && _asistenciaRepository.ExisteRegistro(empleado.Id, fecha.Value);
            if (repetidoEnArchivo || yaEnBase)
            {
                resultado.RegistrosDuplicadosOmitidos++;
                continue;
            }

            var registro = new RegistroAsistencia
            {
                Fecha = fecha.Value,
                HoraEntrada = entrada.Value,
                HoraSalida = salida.Value,
                MinutosDemora = CalculadoraAsistencia.CalcularMinutosDemora(fecha.Value, entrada.Value, feriados),
                HorasExtras = CalculadoraAsistencia.CalcularHorasExtras(fecha.Value, entrada.Value, salida.Value, feriados)
            };

            // Empleado que ya estaba en la BD: alcanza con el Id.
            // Empleado nuevo (todavía sin Id): se enlaza por la navegación y EF completa el Id al guardar.
            if (empleado.Id > 0)
                registro.EmpleadoId = empleado.Id;
            else
                registro.Empleado = empleado;

            registros.Add(registro);
        }

        return registros;
    }

    // ── Lectura de celdas: Excel puede guardar fechas/horas como fecha, número serial o texto ──

    private static DateTime? LeerFecha(IXLCell celda)
    {
        var valor = celda.Value;

        if (valor.IsDateTime)
            return valor.GetDateTime().Date;

        if (valor.IsNumber)
        {
            double numero = valor.GetNumber();
            return numero is >= 1 and < 2958466 ? DateTime.FromOADate(numero).Date : null;
        }

        if (valor.IsText && DateTime.TryParse(valor.GetText(), CulturaAr, DateTimeStyles.None, out var fecha))
            return fecha.Date;

        return null;
    }

    private static TimeSpan? LeerHora(IXLCell celda)
    {
        var valor = celda.Value;
        TimeSpan? hora = null;

        if (valor.IsTimeSpan)
            hora = valor.GetTimeSpan();
        else if (valor.IsDateTime)
            hora = valor.GetDateTime().TimeOfDay;
        else if (valor.IsNumber)
            hora = DateTime.FromOADate(valor.GetNumber()).TimeOfDay; // fracción del día: 0,5 = 12:00
        else if (valor.IsText && TimeSpan.TryParse(valor.GetText(), out var texto))
            hora = texto;

        // Redondeamos al minuto para evitar errores de decimales (07:59:59.999)
        return hora is null ? null : TimeSpan.FromMinutes(Math.Round(hora.Value.TotalMinutes));
    }
}
