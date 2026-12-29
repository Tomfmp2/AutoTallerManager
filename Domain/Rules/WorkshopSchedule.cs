namespace Domain.Rules;

/// <summary>Horario de atención. Las fechas llegan en UTC y se comparan en la hora de Colombia.</summary>
public static class WorkshopSchedule
{
    public static readonly TimeZoneInfo TimeZone = TimeZoneInfo.FindSystemTimeZoneById("America/Bogota");

    private static readonly TimeSpan Opening = TimeSpan.FromHours(7);
    private static readonly TimeSpan WeekdayClosing = TimeSpan.FromHours(17);
    private static readonly TimeSpan SaturdayClosing = TimeSpan.FromHours(12);

    /// <summary>Tope de horas para un trabajo. Evita que un cero de más aplace la entrega varios años.</summary>
    public const int MaxJobHours = 200;

    public static DateTime ToLocal(DateTime utc) => TimeZoneInfo.ConvertTimeFromUtc(utc, TimeZone);

    /// <summary>Una fecha sin zona se entiende como hora de Colombia; PostgreSQL solo guarda UTC.</summary>
    public static DateTime ToUtc(DateTime date) => date.Kind == DateTimeKind.Unspecified
        ? TimeZoneInfo.ConvertTimeToUtc(date, TimeZone)
        : date.ToUniversalTime();

    /// <summary>Devuelve el motivo por el que la cita no cabe en el horario, o null si cabe.</summary>
    public static string? FindConflict(DateTime startUtc, TimeSpan duration, DateTime nowUtc)
    {
        if (startUtc <= nowUtc)
            return "La fecha de la cita ya pasó.";

        var start = ToLocal(startUtc);
        if (ClosingOn(start.DayOfWeek) is not { } closing)
            return "El taller está cerrado los domingos.";
        if (start.TimeOfDay >= Opening && start.TimeOfDay + duration <= closing)
            return null;

        return start.DayOfWeek == DayOfWeek.Saturday
            ? "Los sábados se atiende de 7:00 a. m. a 12:00 m. y el servicio no cabe en ese horario."
            : "De lunes a viernes se atiende de 7:00 a. m. a 5:00 p. m. y el servicio no cabe en ese horario.";
    }

    /// <summary>Suma horas de taller abierto: lo que no cabe hoy sigue el próximo día de atención.</summary>
    public static DateTime AddWorkingHours(DateTime startUtc, int hours)
    {
        var remaining = TimeSpan.FromHours(hours);
        var moment = ToLocal(startUtc);
        while (true)
        {
            if (moment.TimeOfDay < Opening)
                moment = moment.Date + Opening;

            var available = (ClosingOn(moment.DayOfWeek) ?? Opening) - moment.TimeOfDay;
            if (available >= remaining)
                return ToUtc(DateTime.SpecifyKind(moment + remaining, DateTimeKind.Unspecified));

            if (available > TimeSpan.Zero)
                remaining -= available;
            moment = moment.Date.AddDays(1);
        }
    }

    private static TimeSpan? ClosingOn(DayOfWeek day) => day switch
    {
        DayOfWeek.Sunday => null,
        DayOfWeek.Saturday => SaturdayClosing,
        _ => WeekdayClosing
    };
}
