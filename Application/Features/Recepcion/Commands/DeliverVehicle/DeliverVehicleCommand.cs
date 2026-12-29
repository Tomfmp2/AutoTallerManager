using Application.Abstractions;
using Application.Common;
using Domain.Constants;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Application.Features.Recepcion.Commands.DeliverVehicle;

/// <summary>El cliente recogió el vehículo: la orden queda cerrada.</summary>
public record DeliverVehicleCommand(int ServiceOrderId) : IRequest<Result>;

public class DeliverVehicleCommandHandler : IRequestHandler<DeliverVehicleCommand, Result>
{
    private readonly IApplicationDbContext _context;

    public DeliverVehicleCommandHandler(IApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<Result> Handle(DeliverVehicleCommand request, CancellationToken cancellationToken)
    {
        var order = await _context.ServiceOrders
            .Include(o => o.OrderStatus)
            .FirstOrDefaultAsync(o => o.Id == request.ServiceOrderId, cancellationToken);
        if (order is null)
            return Result.NotFound("Orden no encontrada.");

        var moved = await _context.MoveToAsync(order, OrderStatusNames.Delivered, cancellationToken);
        if (moved.IsFailure)
            return moved;

        order.ActualDeliveryDate = DateTime.UtcNow;
        await _context.SaveChangesAsync(cancellationToken);
        return Result.Success();
    }
}
