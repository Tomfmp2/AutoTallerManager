using Application.Abstractions;
using Application.Common;
using Domain.Constants;
using MediatR;
using Microsoft.EntityFrameworkCore;
using System.Text.Json.Serialization;

namespace Application.Features.JefeTaller.Commands.RejectOrder;

/// <summary>El taller no puede atender el vehículo: la orden se cancela y el cliente recibe el motivo.</summary>
public class JefeRejectOrderCommand : IRequest<Result>
{
    [JsonIgnore]
    public int ServiceOrderId { get; set; }
    public string Reason { get; set; } = string.Empty;
}

public class JefeRejectOrderCommandHandler : IRequestHandler<JefeRejectOrderCommand, Result>
{
    private readonly IApplicationDbContext _context;

    public JefeRejectOrderCommandHandler(IApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<Result> Handle(JefeRejectOrderCommand request, CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(request.Reason))
            return Result.Failure("Escribe el motivo del rechazo.");

        var order = await _context.ServiceOrders
            .Include(o => o.OrderStatus)
            .Include(o => o.Vehicle)
            .FirstOrDefaultAsync(o => o.Id == request.ServiceOrderId, cancellationToken);
        if (order is null)
            return Result.NotFound("Orden no encontrada.");

        var moved = await _context.MoveToAsync(order, OrderStatusNames.Cancelled, cancellationToken);
        if (moved.IsFailure)
            return moved;

        order.AddObservation($"Rechazada por el taller: {request.Reason.Trim()}");
        await _context.NotifyOwnerAsync(order, "Solicitud rechazada",
            $"No podemos atender tu vehículo {order.Vehicle!.DisplayName()}. Motivo: {request.Reason.Trim()}", cancellationToken);
        await _context.SaveChangesAsync(cancellationToken);
        return Result.Success();
    }
}
