using Application.Abstractions;
using Application.Common;
using Domain.Constants;
using Domain.Rules;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Application.Features.Recepcion.Queries;

/// <param name="TodayAppointments">Citas de hoy que siguen en pie.</param>
/// <param name="ToInvoice">Diagnósticos que esperan cotización.</param>
/// <param name="ToCollect">Cotizaciones aprobadas que esperan el pago.</param>
/// <param name="ToDeliver">Vehículos terminados que el cliente no ha recogido.</param>
public record ReceptionStatsDto(
    int TodayAppointments, int PendingAppointments, int ToInvoice, int ToCollect, int InProgress, int ToDeliver, int TotalClients);

public record GetReceptionStatsQuery : IRequest<Result<ReceptionStatsDto>>;

public class GetReceptionStatsQueryHandler : IRequestHandler<GetReceptionStatsQuery, Result<ReceptionStatsDto>>
{
    private readonly IApplicationDbContext _context;

    public GetReceptionStatsQueryHandler(IApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<Result<ReceptionStatsDto>> Handle(GetReceptionStatsQuery request, CancellationToken cancellationToken)
    {
        var byStatus = await _context.ServiceOrders
            .GroupBy(o => o.OrderStatus!.Name)
            .Select(g => new { Status = g.Key, Count = g.Count() })
            .ToDictionaryAsync(g => g.Status, g => g.Count, cancellationToken);
        int Count(string status) => byStatus.GetValueOrDefault(status);

        var startOfDay = WorkshopSchedule.ToUtc(WorkshopSchedule.ToLocal(DateTime.UtcNow).Date);
        var today = await _context.ServiceOrders.CountAsync(
            o => o.ScheduledDate >= startOfDay && o.ScheduledDate < startOfDay.AddDays(1) && !o.OrderStatus!.IsFinal, cancellationToken);

        return new ReceptionStatsDto(
            today,
            Count(OrderStatusNames.Pending),
            Count(OrderStatusNames.Diagnosed),
            Count(OrderStatusNames.AwaitingPayment),
            Count(OrderStatusNames.InProgress),
            Count(OrderStatusNames.Completed),
            await _context.Customers.CountAsync(cancellationToken));
    }
}
