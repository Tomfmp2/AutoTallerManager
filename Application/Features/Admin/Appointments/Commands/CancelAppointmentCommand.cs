using Application.Abstractions;
using Application.Common;
using Domain.Constants;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Application.Features.Admin.Appointments.Commands;

/// <summary>Cancela una orden que todavía no se ha pagado.</summary>
public record CancelAppointmentCommand(int OrderId) : IRequest<Result>;

public class CancelAppointmentCommandHandler : IRequestHandler<CancelAppointmentCommand, Result>
{
    private readonly IApplicationDbContext _context;

    public CancelAppointmentCommandHandler(IApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<Result> Handle(CancelAppointmentCommand request, CancellationToken cancellationToken)
    {
        var order = await _context.ServiceOrders
            .Include(o => o.OrderStatus)
            .Include(o => o.Vehicle)
            .Include(o => o.Invoice)
            .FirstOrDefaultAsync(o => o.Id == request.OrderId, cancellationToken);
        if (order is null)
            return Result.NotFound("Orden no encontrada.");

        var moved = await _context.MoveToAsync(order, OrderStatusNames.Cancelled, cancellationToken);
        if (moved.IsFailure)
            return moved;

        if (order.Invoice is not null)
            order.Invoice.PaymentStatus = InvoiceStatusNames.Voided;

        await _context.NotifyOwnerAsync(order, "Cita cancelada",
            $"Tu cita del vehículo {order.Vehicle!.DisplayName()} fue cancelada por el taller.", cancellationToken);
        await _context.SaveChangesAsync(cancellationToken);
        return Result.Success();
    }
}
