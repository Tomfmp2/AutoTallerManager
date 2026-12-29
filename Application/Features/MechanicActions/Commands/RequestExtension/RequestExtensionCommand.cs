using Application.Abstractions;
using Application.Common;
using Domain.Entities;
using Domain.Rules;
using MediatR;
using Microsoft.EntityFrameworkCore;
using System.Text.Json.Serialization;

namespace Application.Features.MechanicActions.Commands.RequestExtension;

/// <summary>El trabajo necesita más horas: se corre la entrega y el cliente se entera con el motivo.</summary>
public class RequestExtensionCommand : IRequest<Result>
{
    [JsonIgnore]
    public int MechanicId { get; set; }
    [JsonIgnore]
    public int ServiceOrderId { get; set; }
    public int ExtraHours { get; set; }
    public string Reason { get; set; } = string.Empty;
}

public class RequestExtensionCommandHandler : IRequestHandler<RequestExtensionCommand, Result>
{
    private readonly IApplicationDbContext _context;

    public RequestExtensionCommandHandler(IApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<Result> Handle(RequestExtensionCommand request, CancellationToken cancellationToken)
    {
        if (request.ExtraHours is < 1 or > WorkshopSchedule.MaxJobHours)
            return Result.Failure($"Pide entre 1 y {WorkshopSchedule.MaxJobHours} horas más.");
        if (string.IsNullOrWhiteSpace(request.Reason))
            return Result.Failure("Escribe por qué hace falta más tiempo.");

        var found = await _context.FindStartedOrderAsync(request.ServiceOrderId, request.MechanicId, cancellationToken);
        if (found.IsFailure)
            return found;

        var order = found.Value;
        // El reloj del mecánico se mide contra las horas del último diagnóstico.
        var diagnostic = await _context.ServiceOrderReports
            .Where(r => r.ServiceOrderId == order.Id && r.IsDiagnostic)
            .OrderByDescending(r => r.CreatedAt)
            .FirstAsync(cancellationToken);
        diagnostic.EstimatedHours = (diagnostic.EstimatedHours ?? 0) + request.ExtraHours;
        order.EstimatedDeliveryDate = WorkshopSchedule.AddWorkingHours(order.EstimatedDeliveryDate ?? DateTime.UtcNow, request.ExtraHours);

        _context.ServiceOrderReports.Add(new ServiceOrderReport
        {
            ServiceOrderId = order.Id,
            MechanicId = request.MechanicId,
            ReportText = $"Se necesitan {request.ExtraHours} h más: {request.Reason.Trim()}"
        });
        await _context.NotifyOwnerAsync(order, "Tu vehículo tardará un poco más",
            $"El trabajo del vehículo {order.Vehicle!.DisplayName()} necesita {request.ExtraHours} h más. Motivo: {request.Reason.Trim()} " +
            $"Nueva entrega estimada: {WorkshopSchedule.ToLocal(order.EstimatedDeliveryDate.Value):dd/MM/yyyy HH:mm}.", cancellationToken);
        await _context.SaveChangesAsync(cancellationToken);
        return Result.Success();
    }
}
