using Application.Abstractions;
using Application.Common;
using Domain.Constants;
using MediatR;

namespace Application.Features.Facturas.Commands.ApproveInvoice;

/// <param name="CustomerUserId">Cliente que aprueba, o null si recepción registra su aprobación.</param>
public record ApproveInvoiceCommand(int InvoiceId, int? CustomerUserId) : IRequest<Result>;

public class ApproveInvoiceCommandHandler : IRequestHandler<ApproveInvoiceCommand, Result>
{
    private readonly IApplicationDbContext _context;

    public ApproveInvoiceCommandHandler(IApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<Result> Handle(ApproveInvoiceCommand request, CancellationToken cancellationToken)
    {
        var found = await _context.FindInvoiceAsync(request.InvoiceId, request.CustomerUserId, cancellationToken);
        if (found.IsFailure)
            return found;

        var invoice = found.Value;
        var moved = await _context.MoveToAsync(invoice.ServiceOrder!, OrderStatusNames.AwaitingPayment, cancellationToken);
        if (moved.IsFailure)
            return moved;

        invoice.PaymentStatus = InvoiceStatusNames.Approved;
        await _context.SaveChangesAsync(cancellationToken);
        return Result.Success();
    }
}
