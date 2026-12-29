using Application.Abstractions;
using Application.Common;
using Domain.Constants;
using Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace Application.Features.MechanicActions;

internal static class AssignedOrderLookup
{
    /// <summary>La orden, solo si está asignada a este mecánico.</summary>
    public static async Task<Result<ServiceOrder>> FindAssignedOrderAsync(
        this IApplicationDbContext db, int orderId, int mechanicId, CancellationToken cancellationToken)
    {
        var order = await db.ServiceOrders
            .Include(o => o.OrderStatus)
            .Include(o => o.Vehicle)
            .FirstOrDefaultAsync(o => o.Id == orderId && o.MechanicId == mechanicId, cancellationToken);
        return order is null
            ? Result<ServiceOrder>.NotFound("La orden no existe o no está asignada a ti.")
            : order;
    }

    /// <summary>La orden asignada, solo si el mecánico ya empezó el trabajo.</summary>
    public static async Task<Result<ServiceOrder>> FindStartedOrderAsync(
        this IApplicationDbContext db, int orderId, int mechanicId, CancellationToken cancellationToken)
    {
        var order = await db.FindAssignedOrderAsync(orderId, mechanicId, cancellationToken);
        if (order.IsFailure)
            return order;
        if (order.Value.OrderStatus!.Name != OrderStatusNames.InProgress || order.Value.ActualStartDate is null)
            return Result<ServiceOrder>.Failure("Primero hay que iniciar el mantenimiento.");
        return order;
    }
}
