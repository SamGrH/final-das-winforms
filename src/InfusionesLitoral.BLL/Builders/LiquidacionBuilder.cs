using InfusionesLitoral.BLL.Services;
using InfusionesLitoral.BLL.Strategies;
using InfusionesLitoral.Entities.Enums;
using InfusionesLitoral.Entities.Models;

namespace InfusionesLitoral.BLL.Builders;

public class LiquidacionBuilder
{
    private const decimal DivisorHoraNormal = 200m;          // PDF: hora normal = sueldo base / 200
    private const decimal DiasDelMes = 30m;                  // PDF: sueldo diario = sueldo base / 30
    private const decimal PorcentajeDescuentoDemora = 0.10m; // PDF: 10% del sueldo diario

    private readonly int _empleadoId;
    private readonly int _anio;
    private readonly int _mes;
    private decimal? _sueldoBase;
    private readonly List<LiquidacionDetalle> _detalles = new();

    public LiquidacionBuilder(int empleadoId, int anio, int mes)
    {
        _empleadoId = empleadoId;
        _anio = anio;
        _mes = mes;
    }

    public LiquidacionBuilder ConSueldoBase(decimal sueldoBase)
    {
        if (_sueldoBase.HasValue)
            throw new InvalidOperationException("El sueldo base ya fue establecido en esta liquidación.");

        if (sueldoBase <= 0)
            throw new ArgumentException("El sueldo base debe ser mayor a cero.");

        _sueldoBase = sueldoBase;
        _detalles.Add(new LiquidacionDetalle
        {
            Tipo = TipoDetalleLiquidacion.SueldoBase,
            Descripcion = "Sueldo base",
            Cantidad = 1,
            Monto = sueldoBase
        });
        return this;
    }

    public LiquidacionBuilder AgregarAdicionales(IEnumerable<ConceptoSalarial> conceptos)
        => AgregarConceptos(conceptos, TipoConcepto.Adicional, TipoDetalleLiquidacion.Adicional);

    public LiquidacionBuilder AgregarDeducciones(IEnumerable<ConceptoSalarial> conceptos)
        => AgregarConceptos(conceptos, TipoConcepto.Deduccion, TipoDetalleLiquidacion.Deduccion);

    public LiquidacionBuilder AgregarHorasExtras(
        IEnumerable<RegistroAsistencia> registros,
        IReadOnlySet<DateTime> feriados,
        CalculoHoraExtraStrategyFactory factory)
    {
        decimal valorHoraNormal = ObtenerSueldoBase() / DivisorHoraNormal;

        var gruposPorTipo = registros
            .Select(r =>
            {
                var estrategia = factory.Crear(r.Fecha, feriados);
                decimal horas = estrategia.CalcularCantidadHoras(r.HoraEntrada, r.HoraSalida);
                return new { HorasExtras = horas, Estrategia = estrategia };
            })
            .Where(x => x.HorasExtras > 0)
            .GroupBy(x => x.Estrategia.TipoDetalle);

        foreach (var grupo in gruposPorTipo)
        {
            var estrategia = grupo.First().Estrategia;
            decimal totalHoras = grupo.Sum(x => x.HorasExtras);

            _detalles.Add(new LiquidacionDetalle
            {
                Tipo = estrategia.TipoDetalle,
                Descripcion = estrategia.Descripcion,
                Cantidad = totalHoras,
                Monto = estrategia.Calcular(valorHoraNormal, totalHoras)
            });
        }
        return this;
    }

    public LiquidacionBuilder AgregarDescuentosPorDemora(
        IEnumerable<RegistroAsistencia> registros,
        IReadOnlySet<DateTime> feriados)
    {
        int diasConDemora = registros.Count(r =>
            CalculadoraAsistencia.TieneDemoraPenalizable(
                CalculadoraAsistencia.CalcularMinutosDemora(r.Fecha, r.HoraEntrada, feriados)));
        if (diasConDemora == 0)
            return this;

        decimal descuentoPorDia = Math.Round(ObtenerSueldoBase() / DiasDelMes * PorcentajeDescuentoDemora, 2);

        _detalles.Add(new LiquidacionDetalle
        {
            Tipo = TipoDetalleLiquidacion.DescuentoDemora,
            Descripcion = $"Descuento por demora de {CalculadoraAsistencia.MinutosToleranciaDemora} min o más",
            Cantidad = diasConDemora,
            Monto = descuentoPorDia * diasConDemora
        });
        return this;
    }

    public Liquidacion Build()
    {
        decimal sueldoBase = ObtenerSueldoBase();

        var liquidacion = new Liquidacion
        {
            EmpleadoId = _empleadoId,
            Anio = _anio,
            Mes = _mes,
            FechaLiquidacion = DateTime.Now,
            SueldoBase = sueldoBase,
            TotalAdicionales = SumarDetalles(TipoDetalleLiquidacion.Adicional),
            TotalHorasExtras = SumarDetalles(TipoDetalleLiquidacion.HoraExtra50, TipoDetalleLiquidacion.HoraExtra100),
            TotalDeducciones = SumarDetalles(TipoDetalleLiquidacion.Deduccion),
            TotalDescuentosDemora = SumarDetalles(TipoDetalleLiquidacion.DescuentoDemora),
            Detalles = new List<LiquidacionDetalle>(_detalles)
        };

        liquidacion.SueldoNeto = liquidacion.SueldoBase
                               + liquidacion.TotalAdicionales
                               + liquidacion.TotalHorasExtras
                               - liquidacion.TotalDeducciones
                               - liquidacion.TotalDescuentosDemora;

        return liquidacion;
    }

    // ----- Métodos privados de apoyo -----

    private LiquidacionBuilder AgregarConceptos(
        IEnumerable<ConceptoSalarial> conceptos, TipoConcepto tipoConcepto, TipoDetalleLiquidacion tipoDetalle)
    {
        decimal sueldoBase = ObtenerSueldoBase();

        foreach (var concepto in conceptos.Where(c => c.Activo && c.Tipo == tipoConcepto))
        {
            _detalles.Add(new LiquidacionDetalle
            {
                Tipo = tipoDetalle,
                Descripcion = concepto.Nombre,
                Cantidad = 1,
                Monto = CalcularMontoConcepto(concepto, sueldoBase)
            });
        }
        return this;
    }

    private static decimal CalcularMontoConcepto(ConceptoSalarial concepto, decimal sueldoBase)
        => concepto.TipoCalculo switch
        {
            TipoCalculoConcepto.Fijo => concepto.Valor,
            TipoCalculoConcepto.Porcentaje => Math.Round(sueldoBase * (concepto.Valor / 100m), 2),
            _ => throw new InvalidOperationException($"Tipo de cálculo no soportado: {concepto.TipoCalculo}")
        };

    private decimal SumarDetalles(params TipoDetalleLiquidacion[] tipos)
        => _detalles.Where(d => tipos.Contains(d.Tipo)).Sum(d => d.Monto);

    private decimal ObtenerSueldoBase()
        => _sueldoBase ?? throw new InvalidOperationException("Primero hay que llamar a ConSueldoBase().");
}