using Application.Abstractions;
using Domain.Constants;
using Domain.Entities;
using Domain.Rules;
using Microsoft.EntityFrameworkCore;

namespace Application.Common;

public static class ServiceOrderExtensions
{
    /// <summary>
    /// Todo lo que hace falta para mostrar una orden: vehículo, dueño, servicio, mecánico, repuestos y factura.
    /// Sin filtros: la orden conserva los datos de lo que después se dio de baja.
    /// </summary>
    public static IQueryable<ServiceOrder> IncludeDetails(this IQueryable<ServiceOrder> orders) => orders
        .IgnoreQueryFilters()
        .Include(o => o.Vehicle)
            .ThenInclude(v => v!.OwnerHistories)
                .ThenInclude(h => h.Customer)
                    .ThenInclude(c => c!.Person)
        .Include(o => o.Vehicle)
            .ThenInclude(v => v!.Model)
                .ThenInclude(m => m!.Brand)
        .Include(o => o.ServiceType)
        .Include(o => o.OrderStatus)
        .Include(o => o.Mechanic)
            .ThenInclude(m => m!.Person)
        .Include(o => o.ServiceOrderParts)
            .ThenInclude(p => p.Part)
        .Include(o => o.Invoice);

    /// <summary>Cambia el estado de la orden si el recorrido lo permite. La orden debe traer cargado su estado actual.</summary>
    public static async Task<Result> MoveToAsync(
        this IApplicationDbContext db, ServiceOrder order, string target, CancellationToken cancellationToken)
    {
        var current = order.OrderStatus!.Name;
        if (!OrderWorkflow.CanMove(current, target))
            return Result.Failure(
                $"La orden está en «{OrderStatusNames.Label(current)}» y no puede pasar a «{OrderStatusNames.Label(target)}».");

        order.OrderStatus = await db.OrderStatuses.FirstAsync(s => s.Name == target, cancellationToken);
        order.OrderStatusId = order.OrderStatus.Id;
        return Result.Success();
    }

    /// <summary>Usuario del dueño actual del vehículo. Es null si el cliente fue registrado en recepción y no tiene cuenta.</summary>
    public static Task<int?> FindOwnerUserIdAsync(
        this IApplicationDbContext db, int vehicleId, CancellationToken cancellationToken) =>
        db.VehicleOwnerHistories
            .Where(h => h.VehicleId == vehicleId && h.EndDate == null)
            .Join(db.Users, h => h.Customer!.PersonId, u => u.PersonId, (_, u) => (int?)u.Id)
            .FirstOrDefaultAsync(cancellationToken);

    public static async Task NotifyOwnerAsync(
        this IApplicationDbContext db, ServiceOrder order, string title, string message, CancellationToken cancellationToken)
    {
        if (await db.FindOwnerUserIdAsync(order.VehicleId, cancellationToken) is { } userId)
            db.Notify(userId, title, message);
    }

    public static void Notify(this IApplicationDbContext db, int userId, string title, string message) =>
        db.Notifications.Add(new Notification { UserId = userId, Title = title, Message = message });

    public static string Number(this ServiceOrder order) => $"OS-{order.Id:D6}";

    /// <summary>Placa del vehículo o, si no tiene, su VIN.</summary>
    public static string DisplayName(this Vehicle vehicle) => vehicle.LicensePlate ?? vehicle.VIN ?? $"#{vehicle.Id}";
}
