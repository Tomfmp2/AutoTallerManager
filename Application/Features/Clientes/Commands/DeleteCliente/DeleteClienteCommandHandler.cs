using Application.Abstractions;
using Application.Common;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Application.Features.Clientes.Commands.DeleteCliente;

public class DeleteClienteCommandHandler : IRequestHandler<DeleteClienteCommand, Result>
{
    private readonly IApplicationDbContext _db;

    public DeleteClienteCommandHandler(IApplicationDbContext db)
    {
        _db = db;
    }

    public async Task<Result> Handle(DeleteClienteCommand request, CancellationToken cancellationToken)
    {
        var customer = await _db.Customers
            .FirstOrDefaultAsync(c => c.Id == request.Id, cancellationToken);

        if (customer is null)
            return Result.NotFound($"No se encontró el cliente con ID {request.Id}.");

        var hasOpenOrders = await _db.ServiceOrders.AnyAsync(o =>
            !o.OrderStatus!.IsFinal &&
            o.Vehicle!.OwnerHistories.Any(h => h.EndDate == null && h.CustomerId == customer.Id), cancellationToken);
        if (hasOpenOrders)
            return Result.Failure("El cliente tiene órdenes abiertas. Ciérralas antes de darlo de baja.");

        customer.IsActive = false;
        await _db.SaveChangesAsync(cancellationToken);
        return Result.Success();
    }
}
