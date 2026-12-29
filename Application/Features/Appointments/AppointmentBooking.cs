using Application.Abstractions;
using Application.Common;
using Domain.Constants;
using Domain.Entities;
using Domain.Rules;
using Microsoft.EntityFrameworkCore;

namespace Application.Features.Appointments;

/// <summary>Reglas para reservar una cita. Las comparten el cliente y recepción.</summary>
internal static class AppointmentBooking
{
    private static readonly string[] BookedStatuses = [OrderStatusNames.Pending, OrderStatusNames.Scheduled];

    public static async Task<Result<int>> BookAsync(
        IApplicationDbContext db, ServiceOrder order, DateTime requestedDate, CancellationToken cancellationToken)
    {
        var serviceType = await db.ServiceTypes.FirstOrDefaultAsync(s => s.Id == order.ServiceTypeId, cancellationToken);
        if (serviceType is null)
            return Result<int>.Failure("El tipo de servicio no existe.");

        var start = WorkshopSchedule.ToUtc(requestedDate);
        var duration = Duration(serviceType.EstimatedDurationHours);
        if (WorkshopSchedule.FindConflict(start, duration, DateTime.UtcNow) is { } conflict)
            return Result<int>.Failure(conflict);

        var hasActiveOrder = await db.ServiceOrders
            .AnyAsync(o => o.VehicleId == order.VehicleId && !o.OrderStatus!.IsFinal, cancellationToken);
        if (hasActiveOrder)
            return Result<int>.Failure("El vehículo ya tiene una orden abierta. Hay que cerrarla antes de pedir otra cita.");

        if (!await HasFreeMechanicAsync(db, start, start + duration, cancellationToken))
            return Result<int>.Failure("No hay mecánicos disponibles a esa hora. Elige otra.");

        order.OrderStatus = await db.OrderStatuses.FirstAsync(s => s.Name == OrderStatusNames.Pending, cancellationToken);
        order.ScheduledDate = start;
        db.ServiceOrders.Add(order);
        await db.SaveChangesAsync(cancellationToken);
        return Result<int>.Success(order.Id);
    }

    private static TimeSpan Duration(decimal? hours) => TimeSpan.FromHours((double)(hours ?? 1m));

    private static async Task<bool> HasFreeMechanicAsync(
        IApplicationDbContext db, DateTime start, DateTime end, CancellationToken cancellationToken)
    {
        var mechanics = await db.Users
            .CountAsync(u => u.UserRoles.Any(r => r.Role!.Name == RoleNames.Mechanic), cancellationToken);

        // El servicio más largo cabe en un día de trabajo: basta con mirar las citas del día anterior a esta parte.
        var nearby = await db.ServiceOrders
            .Where(o => BookedStatuses.Contains(o.OrderStatus!.Name) && o.ScheduledDate < end && o.ScheduledDate > start.AddDays(-1))
            .Select(o => new { Start = o.ScheduledDate!.Value, Hours = o.ServiceType!.EstimatedDurationHours })
            .ToListAsync(cancellationToken);

        return nearby.Count(o => o.Start + Duration(o.Hours) > start) < mechanics;
    }
}
