using Application.Abstractions;
using Application.Common;
using MediatR;
using Microsoft.EntityFrameworkCore;
using System.Text.Json.Serialization;

namespace Application.Features.MechanicActions.Commands.StartMaintenance;

public class StartMaintenanceCommand : IRequest<Result<bool>>
{
    [JsonIgnore]
    public int MechanicId { get; set; }
    public int ServiceOrderId { get; set; }
}

public class StartMaintenanceCommandHandler : IRequestHandler<StartMaintenanceCommand, Result<bool>>
{
    private readonly IApplicationDbContext _context;

    public StartMaintenanceCommandHandler(IApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<Result<bool>> Handle(StartMaintenanceCommand request, CancellationToken cancellationToken)
    {
        var order = await _context.ServiceOrders
            .Include(o => o.OrderStatus)
            .FirstOrDefaultAsync(o => o.Id == request.ServiceOrderId && o.MechanicId == request.MechanicId, cancellationToken);

        if (order == null) return Result<bool>.Failure("Orden no encontrada o no asignada a ti.");
        
        if (order.OrderStatus?.Name != "EnProceso")
            return Result<bool>.Failure("La orden no está en estado En Proceso (pagada).");

        if (order.ActualStartDate != null)
            return Result<bool>.Failure("El mantenimiento ya fue iniciado.");

        order.ActualStartDate = DateTime.UtcNow;
        order.LastModifiedAt = DateTime.UtcNow;

        _context.ServiceOrders.Update(order);
        await _context.SaveChangesAsync(cancellationToken);

        return Result<bool>.Success(true);
    }
}
