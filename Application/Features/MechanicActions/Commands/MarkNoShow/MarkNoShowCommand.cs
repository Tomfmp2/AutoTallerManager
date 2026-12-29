using Application.Abstractions;
using Application.Common;
using Domain.Constants;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Application.Features.MechanicActions.Commands.MarkNoShow;

/// <summary>El cliente no llegó a la cita. Se espera una hora antes de poder marcarlo.</summary>
public record MarkNoShowCommand(int OrderId) : IRequest<Result>;

public class MarkNoShowCommandHandler : IRequestHandler<MarkNoShowCommand, Result>
{
    private static readonly TimeSpan GracePeriod = TimeSpan.FromHours(1);

    private readonly IApplicationDbContext _context;

    public MarkNoShowCommandHandler(IApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<Result> Handle(MarkNoShowCommand request, CancellationToken cancellationToken)
    {
        var order = await _context.ServiceOrders
            .Include(o => o.OrderStatus)
            .Include(o => o.Vehicle)
            .FirstOrDefaultAsync(o => o.Id == request.OrderId, cancellationToken);
        if (order?.ScheduledDate is not { } scheduled)
            return Result.NotFound("La orden no existe o no tiene cita.");
        if (DateTime.UtcNow < scheduled + GracePeriod)
            return Result.Failure("Debe pasar al menos una hora desde la cita para marcar que el cliente no llegó.");

        var moved = await _context.MoveToAsync(order, OrderStatusNames.NoShow, cancellationToken);
        if (moved.IsFailure)
            return moved;

        await _context.NotifyOwnerAsync(order, "Cita vencida",
            $"No llegaste a la cita del vehículo {order.Vehicle!.DisplayName()}. Puedes pedir otra cuando quieras.", cancellationToken);
        await _context.SaveChangesAsync(cancellationToken);
        return Result.Success();
    }
}
