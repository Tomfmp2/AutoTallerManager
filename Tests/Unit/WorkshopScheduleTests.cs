using Domain.Rules;

namespace AutoTaller.Tests.Unit;

public class WorkshopScheduleTests
{
    // Miércoles 7 de enero de 2026, 6:00 a. m. en Colombia (UTC-5)
    private static readonly DateTime Now = new(2026, 1, 7, 11, 0, 0, DateTimeKind.Utc);

    [Theory]
    [InlineData("2026-01-07T09:00", 3, "2026-01-07T12:00")] // cabe el mismo día
    [InlineData("2026-01-07T15:00", 5, "2026-01-08T10:00")] // sigue al otro día
    [InlineData("2026-01-09T16:00", 8, "2026-01-12T09:00")] // viernes, sábado corto y lunes
    [InlineData("2026-01-07T21:50", 5, "2026-01-08T12:00")] // de noche no se trabaja
    [InlineData("2026-01-07T14:00", 3, "2026-01-07T17:00")] // justo al cierre
    public void La_entrega_solo_cuenta_horas_de_taller_abierto(string start, int hours, string expected) =>
        Assert.Equal(At(expected), WorkshopSchedule.AddWorkingHours(At(start), hours));

    [Theory]
    [InlineData("2026-01-07T07:00", 2)]
    [InlineData("2026-01-07T15:00", 2)] // las 3 p. m. de Colombia son las 8 p. m. en UTC: antes se rechazaba
    [InlineData("2026-01-10T10:00", 2)] // sábado hasta mediodía
    public void Acepta_citas_que_caben_en_el_horario(string local, int hours) =>
        Assert.Null(WorkshopSchedule.FindConflict(At(local), TimeSpan.FromHours(hours), Now));

    [Theory]
    [InlineData("2026-01-07T06:30", 1, "7:00")] // antes de abrir
    [InlineData("2026-01-07T16:00", 2, "5:00")] // terminaría después de cerrar
    [InlineData("2026-01-10T11:00", 2, "sábados")]
    [InlineData("2026-01-11T10:00", 1, "domingos")]
    [InlineData("2026-01-06T10:00", 1, "ya pasó")]
    public void Rechaza_las_que_no_y_dice_por_que(string local, int hours, string reason) =>
        Assert.Contains(reason, WorkshopSchedule.FindConflict(At(local), TimeSpan.FromHours(hours), Now));

    private static DateTime At(string local) => WorkshopSchedule.ToUtc(DateTime.Parse(local));
}
