using Application.Abstractions;
using Application.Common;
using Domain.Constants;
using Domain.Entities;
using Domain.Rules;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Application.Features.Recepcion.Commands.GenerateInvoice;

/// <summary>Arma la factura con el diagnóstico: mano de obra, repuestos e IVA. El cliente decide después.</summary>
public record GenerateInvoiceCommand(int ServiceOrderId) : IRequest<Result<int>>;

public class GenerateInvoiceCommandHandler : IRequestHandler<GenerateInvoiceCommand, Result<int>>
{
    private readonly IApplicationDbContext _context;

    public GenerateInvoiceCommandHandler(IApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<Result<int>> Handle(GenerateInvoiceCommand request, CancellationToken cancellationToken)
    {
        var order = await _context.ServiceOrders
            .Include(o => o.OrderStatus)
            .Include(o => o.ServiceType)
            .Include(o => o.Vehicle)
            .Include(o => o.ServiceOrderParts).ThenInclude(p => p.Part)
            .Include(o => o.Invoice).ThenInclude(i => i!.Details)
            .FirstOrDefaultAsync(o => o.Id == request.ServiceOrderId, cancellationToken);
        if (order is null)
            return Result<int>.NotFound("Orden no encontrada.");

        var moved = await _context.MoveToAsync(order, OrderStatusNames.AwaitingApproval, cancellationToken);
        if (moved.IsFailure)
            return Result<int>.From(moved);

        var hours = await _context.ServiceOrderReports
            .Where(r => r.ServiceOrderId == order.Id && r.IsDiagnostic)
            .OrderByDescending(r => r.CreatedAt)
            .Select(r => r.EstimatedHours)
            .FirstOrDefaultAsync(cancellationToken) ?? 0;

        // Cada orden tiene una sola factura: si el cliente rechazó la anterior, se recalcula sobre la misma.
        order.Invoice ??= new Invoice { InvoiceNumber = $"FAC-{WorkshopSchedule.ToLocal(DateTime.UtcNow):yyyyMMdd}-{order.Id:D6}" };
        order.Invoice.Quote(order, hours);

        await _context.NotifyOwnerAsync(order, "Factura lista",
            $"La factura de tu vehículo {order.Vehicle!.DisplayName()} espera tu aprobación.", cancellationToken);
        await _context.SaveChangesAsync(cancellationToken);
        return Result<int>.Success(order.Invoice.Id);
    }
}
