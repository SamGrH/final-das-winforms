namespace InfusionesLitoral.BLL.Services;

public static class CalculadoraAsistencia
{
    public static readonly TimeSpan InicioJornada = new(8, 0, 0);
    public static readonly TimeSpan FinJornada = new(17, 0, 0);
    public const int MinutosToleranciaDemora = 15;

    public static bool EsDiaNoHabil(DateTime fecha, IReadOnlySet<DateTime> feriados)
        => fecha.DayOfWeek is DayOfWeek.Saturday or DayOfWeek.Sunday
           || feriados.Contains(fecha.Date);

    public static bool TieneDemoraPenalizable(int minutosDemora)
        => minutosDemora >= MinutosToleranciaDemora;

    public static int CalcularMinutosDemora(DateTime fecha, TimeSpan entrada, IReadOnlySet<DateTime> feriados)
    {
        if (EsDiaNoHabil(fecha, feriados) || entrada <= InicioJornada)
            return 0;

        return (int)(entrada - InicioJornada).TotalMinutes;
    }

    public static decimal CalcularHorasExtrasDiaHabil(TimeSpan entrada, TimeSpan salida)
    {
        if (salida <= entrada || salida <= FinJornada)
            return 0m;

        var inicioExtra = entrada > FinJornada ? entrada : FinJornada;
        return Math.Round((decimal)(salida - inicioExtra).TotalHours, 2);
    }

    public static decimal CalcularHorasExtrasDiaNoHabil(TimeSpan entrada, TimeSpan salida)
    {
        if (salida <= entrada)
            return 0m;

        return Math.Round((decimal)(salida - entrada).TotalHours, 2);
    }

    public static decimal CalcularHorasExtras(
        DateTime fecha, TimeSpan entrada, TimeSpan salida, IReadOnlySet<DateTime> feriados)
        => EsDiaNoHabil(fecha, feriados)
            ? CalcularHorasExtrasDiaNoHabil(entrada, salida)
            : CalcularHorasExtrasDiaHabil(entrada, salida);
}
