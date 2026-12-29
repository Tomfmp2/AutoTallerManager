using Application.Abstractions;
using Application.Common;
using Domain.Constants;
using Domain.Entities;
using MediatR;
using System.Text.Json.Serialization;

namespace Application.Features.MechanicActions.Commands.CompleteMaintenance;

public class CompleteMaintenanceCommand : IRequest<Result>
{
    [JsonIgnore]
    public int MechanicId { get; set; }
    [JsonIgnore]
    public int ServiceOrderId { get; set; }
    public string FinalReport { get; set; } = string.Empty;
}

public class CompleteMaintenanceCommandHandler : IRequestHandler<CompleteMaintenanceCommand, Result>
{
    private readonly IApplicationDbContext _context;

    public CompleteMaintenanceCommandHandler(IApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<Result> Handle(CompleteMaintenanceCommand request, CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(request.FinalReport))
            return Result.Failure("Escribe qué se le hizo al vehículo.");

        var found = await _context.FindStartedOrderAsync(request.ServiceOrderId, request.MechanicId, cancellationToken);
        if (found.IsFailure)
            return found;

        var order = found.Value;
        var moved = await _context.MoveToAsync(order, OrderStatusNames.Completed, cancellationToken);
        if (moved.IsFailure)
            return moved;

        order.WorkPerformed = request.FinalReport.Trim();
        _context.ServiceOrderReports.Add(new ServiceOrderReport
        {
            ServiceOrderId = order.Id,
            MechanicId = request.MechanicId,
            ReportText = $"Trabajo terminado: {order.WorkPerformed}"
        });

        var vehicle = order.Vehicle!.DisplayName();
        if (order.ReceptionistId is { } receptionistId)
            _context.Notify(receptionistId, "Mantenimiento terminado", $"El vehículo {vehicle} está listo para entregar (orden #{order.Id}).");
        await _context.NotifyOwnerAsync(order, "Tu vehículo está listo",
            $"Terminamos el trabajo del vehículo {vehicle}. Ya puedes pasar a recogerlo.", cancellationToken);
        await _context.SaveChangesAsync(cancellationToken);
        return Result.Success();
    }
}
