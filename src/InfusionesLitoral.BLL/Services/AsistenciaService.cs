using InfusionesLitoral.BLL.Importers;
using InfusionesLitoral.DAL.Context;
using InfusionesLitoral.DAL.Interfaces;
using InfusionesLitoral.DAL.Repositories;
using InfusionesLitoral.Entities.Common;
using InfusionesLitoral.Entities.DTOs;
using InfusionesLitoral.Entities.Models;

namespace InfusionesLitoral.BLL.Services;

public class AsistenciaService
{
    private readonly IAsistenciaRepository _asistenciaRepository;
    private readonly ExcelImporterService _excelImporter;

    public AsistenciaService()
        : this(new AsistenciaRepository(new DbContextFactory()), new ExcelImporterService())
    {
    }

    public AsistenciaService(IAsistenciaRepository asistenciaRepository, ExcelImporterService excelImporter)
    {
        _asistenciaRepository = asistenciaRepository;
        _excelImporter = excelImporter;
    }

    public Result<List<RegistroAsistencia>> ObtenerPorPeriodo(int anio, int mes, int? empleadoId = null)
    {
        if (mes < 1 || mes > 12)
            return Result.Fail<List<RegistroAsistencia>>("El mes debe estar entre 1 y 12.");

        if (anio < 2000 || anio > 2100)
            return Result.Fail<List<RegistroAsistencia>>("El año ingresado no es válido.");

        return Result.Ok(_asistenciaRepository.ObtenerPorPeriodo(anio, mes, empleadoId));
    }

    public List<(int Anio, int Mes)> ObtenerPeriodosConDatos(int? empleadoId = null)
        => _asistenciaRepository.ObtenerPeriodosConDatos(empleadoId);

    public Result<ImportacionResultado> ImportarDesdeExcel(string rutaArchivo)
        => _excelImporter.Importar(rutaArchivo);

    public ResumenAsistenciaDto CalcularResumen(List<RegistroAsistencia> registros)
    {
        if (registros is null || registros.Count == 0)
            return new ResumenAsistenciaDto();

        return new ResumenAsistenciaDto
        {
            CantidadRegistros = registros.Count,
            CantidadEmpleados = registros.Select(r => r.EmpleadoId).Distinct().Count(),
            DiasConDemoraPenalizable = registros.Count(r => CalculadoraAsistencia.TieneDemoraPenalizable(r.MinutosDemora)),
            TotalHorasExtras = registros.Sum(r => r.HorasExtras)
        };
    }
}