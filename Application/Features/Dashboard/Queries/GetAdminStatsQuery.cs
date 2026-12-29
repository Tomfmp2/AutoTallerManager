using Application.Abstractions;
using Application.Common;
using Domain.Constants;
using Domain.Rules;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Application.Features.Dashboard.Queries;

public class AdminStatsDto
{
    public int TotalUsers { get; set; }
    public int TotalVehicles { get; set; }
    public int TotalAppointments { get; set; }
    /// <summary>Solo facturas pagadas.</summary>
    public decimal TotalRevenue { get; set; }
    public int PartsBelowMinimum { get; set; }
    public List<ChartPoint> AppointmentsByDay { get; set; } = new();
    public List<ChartPoint> AppointmentsByWeek { get; set; } = new();
    public List<ChartPoint> AppointmentsByMonth { get; set; } = new();
    public List<ChartPoint> AppointmentsByYear { get; set; } = new();
}

public record ChartPoint(string Name, int Value);

public record GetAdminStatsQuery : IRequest<Result<AdminStatsDto>>;

public class GetAdminStatsQueryHandler : IRequestHandler<GetAdminStatsQuery, Result<AdminStatsDto>>
{
    private const int YearsShown = 5;
    private static readonly string[] Days = ["Lun", "Mar", "Mié", "Jue", "Vie", "Sáb", "Dom"];
    private static readonly string[] Months = ["Ene", "Feb", "Mar", "Abr", "May", "Jun", "Jul", "Ago", "Sep", "Oct", "Nov", "Dic"];

    private readonly IApplicationDbContext _context;

    public GetAdminStatsQueryHandler(IApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<Result<AdminStatsDto>> Handle(GetAdminStatsQuery request, CancellationToken cancellationToken)
    {
        var today = WorkshopSchedule.ToLocal(DateTime.UtcNow).Date;
        var monday = today.AddDays(-(((int)today.DayOfWeek + 6) % 7));
        var firstYear = today.Year - YearsShown + 1;

        var since = WorkshopSchedule.ToUtc(new DateTime(firstYear, 1, 1));
        var scheduled = await _context.ServiceOrders
            .Where(o => o.ScheduledDate >= since)
            .Select(o => o.ScheduledDate!.Value)
            .ToListAsync(cancellationToken);
        var dates = scheduled.Select(d => WorkshopSchedule.ToLocal(d).Date).ToList();
        var thisMonth = dates.Where(d => d.Year == today.Year && d.Month == today.Month).ToList();

        return new AdminStatsDto
        {
            TotalUsers = await _context.Users.CountAsync(cancellationToken),
            TotalVehicles = await _context.Vehicles.CountAsync(cancellationToken),
            TotalAppointments = await _context.ServiceOrders.CountAsync(cancellationToken),
            TotalRevenue = await _context.Invoices
                .Where(i => i.PaymentStatus == InvoiceStatusNames.Paid)
                .SumAsync(i => i.Total, cancellationToken),
            PartsBelowMinimum = await _context.Parts.CountAsync(p => p.Stock <= p.MinimumStock, cancellationToken),
            AppointmentsByDay = Days.Select((name, i) => new ChartPoint(name, dates.Count(d => d == monday.AddDays(i)))).ToList(),
            AppointmentsByWeek = Enumerable.Range(0, 5)
                .Select(i => new ChartPoint($"Sem {i + 1}", thisMonth.Count(d => (d.Day - 1) / 7 == i))).ToList(),
            AppointmentsByMonth = Months
                .Select((name, i) => new ChartPoint(name, dates.Count(d => d.Year == today.Year && d.Month == i + 1))).ToList(),
            AppointmentsByYear = Enumerable.Range(firstYear, YearsShown)
                .Select(year => new ChartPoint(year.ToString(), dates.Count(d => d.Year == year))).ToList()
        };
    }
}
