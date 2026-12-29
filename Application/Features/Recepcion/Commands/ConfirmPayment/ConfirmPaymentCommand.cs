using Application.Abstractions;
using Application.Common;
using Domain.Constants;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Application.Features.Recepcion.Commands.ConfirmPayment;

/// <summary>Registra el pago, saca los repuestos del inventario y le pasa el vehículo al mecánico.</summary>
public record ConfirmPaymentCommand(int InvoiceId, int PaymentMethodId) : IRequest<Result>;

public class ConfirmPaymentCommandHandler : IRequestHandler<ConfirmPaymentCommand, Result>
{
    private readonly IApplicationDbContext _context;

    public ConfirmPaymentCommandHandler(IApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<Result> Handle(ConfirmPaymentCommand request, CancellationToken cancellationToken)
    {
        var invoice = await _context.Invoices
            .Include(i => i.ServiceOrder).ThenInclude(o => o!.OrderStatus)
            .Include(i => i.ServiceOrder).ThenInclude(o => o!.Vehicle)
            .Include(i => i.ServiceOrder).ThenInclude(o => o!.ServiceOrderParts).ThenInclude(p => p.Part)
            .FirstOrDefaultAsync(i => i.Id == request.InvoiceId, cancellationToken);
        if (invoice is null)
            return Result.NotFound("Factura no encontrada.");
        if (!await _context.PaymentMethods.AnyAsync(m => m.Id == request.PaymentMethodId, cancellationToken))
            return Result.Failure("Elige un método de pago.");

        var order = invoice.ServiceOrder!;
        var moved = await _context.MoveToAsync(order, OrderStatusNames.InProgress, cancellationToken);
        if (moved.IsFailure)
            return moved;

        // Entre el diagnóstico y el pago otra orden pudo gastar las existencias.
        foreach (var line in order.ServiceOrderParts)
        {
            if (line.Part is null || line.Part.Stock < line.Quantity)
                return Result.Failure(
                    $"No alcanza «{line.Part?.Description ?? $"repuesto #{line.PartId}"}»: se necesitan {line.Quantity} y quedan {line.Part?.Stock ?? 0}. " +
                    "Repón el inventario antes de confirmar el pago.");
            line.Part.Stock -= line.Quantity;
        }

        invoice.PaymentStatus = InvoiceStatusNames.Paid;
        invoice.PaymentMethodId = request.PaymentMethodId;

        var vehicle = order.Vehicle!.DisplayName();
        if (order.MechanicId is { } mechanicId)
            _context.Notify(mechanicId, "Vehículo listo para trabajar", $"El pago del vehículo {vehicle} está confirmado (orden #{order.Id}).");
        await _context.NotifyOwnerAsync(order, "Pago recibido",
            $"Recibimos el pago de tu vehículo {vehicle}. El mecánico empezará pronto.", cancellationToken);
        await _context.SaveChangesAsync(cancellationToken);
        return Result.Success();
    }
}
