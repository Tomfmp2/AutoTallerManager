using Application.Abstractions;
using Application.Common;
using Domain.Constants;
using Domain.Rules;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Application.Features.MechanicActions.Commands.StartMaintenance;

/// <summary>Arranca el reloj del trabajo. La orden ya está pagada.</summary>
public record StartMaintenanceCommand(int ServiceOrderId, int MechanicId) : IRequest<Result>;

public class StartMaintenanceCommandHandler : IRequestHandler<StartMaintenanceCommand, Result>
{
    private readonly IApplicationDbContext _context;

    public StartMaintenanceCommandHandler(IApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<Result> Handle(StartMaintenanceCommand request, CancellationToken cancellationToken)
    {
        var found = await _context.FindAssignedOrderAsync(request.ServiceOrderId, request.MechanicId, cancellationToken);
        if (found.IsFailure)
            return found;

        var order = found.Value;
        if (order.OrderStatus!.Name != OrderStatusNames.InProgress)
            return Result.Failure("El trabajo empieza cuando recepción confirma el pago.");
        if (order.ActualStartDate is not null)
            return Result.Failure("El mantenimiento ya fue iniciado.");

        var hours = await _context.ServiceOrderReports
            .Where(r => r.ServiceOrderId == order.Id && r.IsDiagnostic)
            .OrderByDescending(r => r.CreatedAt)
            .Select(r => r.EstimatedHours)
            .FirstOrDefaultAsync(cancellationToken);
        order.ActualStartDate = DateTime.UtcNow;
        order.EstimatedDeliveryDate = WorkshopSchedule.AddWorkingHours(order.ActualStartDate.Value, hours ?? 1);

        await _context.NotifyOwnerAsync(order, "Mantenimiento iniciado",
            $"Ya estamos trabajando en tu vehículo {order.Vehicle!.DisplayName()}.", cancellationToken);
        await _context.SaveChangesAsync(cancellationToken);
        return Result.Success();
    }
}
