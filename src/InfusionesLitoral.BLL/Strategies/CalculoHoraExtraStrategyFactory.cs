namespace InfusionesLitoral.BLL.Strategies;

public class CalculoHoraExtraStrategyFactory
{
    private readonly ICalculoHoraExtraStrategy _diaHabil = new HoraExtraDiaHabilStrategy();
    private readonly ICalculoHoraExtraStrategy _noHabil = new HoraExtraNoHabilStrategy();

    public ICalculoHoraExtraStrategy Crear(DateTime fecha, IReadOnlySet<DateTime> feriados)
    {
        bool esFinDeSemana = fecha.DayOfWeek is DayOfWeek.Saturday or DayOfWeek.Sunday;
        bool esFeriado = feriados.Contains(fecha.Date);

        return esFinDeSemana || esFeriado ? _noHabil : _diaHabil;
    }
}