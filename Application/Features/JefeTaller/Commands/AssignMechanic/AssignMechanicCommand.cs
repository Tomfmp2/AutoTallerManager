using Application.Abstractions;
using Application.Common;
using Domain.Constants;
using Domain.Rules;
using MediatR;
using Microsoft.EntityFrameworkCore;
using System.Text.Json.Serialization;

namespace Application.Features.JefeTaller.Commands.AssignMechanic;

/// <summary>Confirma la cita y le entrega el vehículo a un mecánico para que lo diagnostique.</summary>
public class AssignMechanicCommand : IRequest<Result>
{
    [JsonIgnore]
    public int ServiceOrderId { get; set; }
    public int MechanicId { get; set; }
}

public class AssignMechanicCommandHandler : IRequestHandler<AssignMechanicCommand, Result>
{
    private readonly IApplicationDbContext _context;

    public AssignMechanicCommandHandler(IApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<Result> Handle(AssignMechanicCommand request, CancellationToken cancellationToken)
    {
        var order = await _context.ServiceOrders
            .Include(o => o.OrderStatus)
            .Include(o => o.Vehicle)
            .FirstOrDefaultAsync(o => o.Id == request.ServiceOrderId, cancellationToken);
        if (order is null)
            return Result.NotFound("Orden no encontrada.");

        if (!await _context.IsActiveMechanicAsync(request.MechanicId, cancellationToken))
            return Result.Failure("El mecánico elegido no existe o no está activo.");

        var moved = await _context.MoveToAsync(order, OrderStatusNames.Scheduled, cancellationToken);
        if (moved.IsFailure)
            return moved;

        order.MechanicId = request.MechanicId;

        var vehicle = order.Vehicle!.DisplayName();
        _context.Notify(request.MechanicId, "Nuevo vehículo asignado", $"Diagnostica el vehículo {vehicle} (orden #{order.Id}).");
        var when = order.ScheduledDate is { } date ? $" para el {WorkshopSchedule.ToLocal(date):dd/MM/yyyy HH:mm}" : string.Empty;
        await _context.NotifyOwnerAsync(order, "Cita confirmada", $"Tu cita del vehículo {vehicle} quedó confirmada{when}.", cancellationToken);

        await _context.SaveChangesAsync(cancellationToken);
        return Result.Success();
    }
}
