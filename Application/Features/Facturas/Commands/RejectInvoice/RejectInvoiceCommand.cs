using Application.Abstractions;
using Application.Common;
using Domain.Constants;
using MediatR;

namespace Application.Features.Facturas.Commands.RejectInvoice;

/// <param name="CustomerUserId">Cliente que rechaza, o null si recepción registra su decisión.</param>
public record RejectInvoiceCommand(int InvoiceId, int? CustomerUserId, string Reason) : IRequest<Result>;

public class RejectInvoiceCommandHandler : IRequestHandler<RejectInvoiceCommand, Result>
{
    private readonly IApplicationDbContext _context;

    public RejectInvoiceCommandHandler(IApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<Result> Handle(RejectInvoiceCommand request, CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(request.Reason))
            return Result.Failure("Escribe el motivo del rechazo.");

        var found = await _context.FindInvoiceAsync(request.InvoiceId, request.CustomerUserId, cancellationToken);
        if (found.IsFailure)
            return found;

        var invoice = found.Value;
        var moved = await _context.MoveToAsync(invoice.ServiceOrder!, OrderStatusNames.UnderReview, cancellationToken);
        if (moved.IsFailure)
            return moved;

        invoice.PaymentStatus = InvoiceStatusNames.Rejected;
        invoice.ServiceOrder!.AddObservation($"El cliente rechazó la cotización: {request.Reason.Trim()}");
        await _context.SaveChangesAsync(cancellationToken);
        return Result.Success();
    }
}
