using Application.Abstractions;
using Application.Common;
using Domain.Constants;
using Domain.Entities;
using MediatR;
using Microsoft.EntityFrameworkCore;
using System.Text.Json.Serialization;

namespace Application.Features.JefeTaller.Commands.ApproveOrder;

public class OrderPartDto
{
    public int PartId { get; set; }
    public int Quantity { get; set; }
}

/// <summary>El jefe de taller deja listo el diagnóstico: horas, repuestos y mecánico que hará el trabajo.</summary>
public class JefeApproveOrderCommand : IRequest<Result>
{
    [JsonIgnore]
    public int JefeTallerId { get; set; }
    [JsonIgnore]
    public int ServiceOrderId { get; set; }
    public int AssignedMechanicId { get; set; }
    public int EstimatedDurationHours { get; set; }
    public string DiagnosticNotes { get; set; } = string.Empty;
    public List<OrderPartDto> RequiredParts { get; set; } = new();
}

public class JefeApproveOrderCommandHandler : IRequestHandler<JefeApproveOrderCommand, Result>
{
    private readonly IApplicationDbContext _context;

    public JefeApproveOrderCommandHandler(IApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<Result> Handle(JefeApproveOrderCommand request, CancellationToken cancellationToken)
    {
        var order = await _context.ServiceOrders
            .Include(o => o.OrderStatus)
            .Include(o => o.Vehicle)
            .Include(o => o.ServiceOrderParts)
            .FirstOrDefaultAsync(o => o.Id == request.ServiceOrderId, cancellationToken);
        if (order is null)
            return Result.NotFound("Orden no encontrada.");

        if (!await _context.IsActiveMechanicAsync(request.AssignedMechanicId, cancellationToken))
            return Result.Failure("El mecánico elegido no existe o no está activo.");

        var moved = await _context.MoveToAsync(order, OrderStatusNames.Diagnosed, cancellationToken);
        if (moved.IsFailure)
            return moved;

        var parts = await PriceParts(request.RequiredParts, cancellationToken);
        if (parts.IsFailure)
            return parts;

        // Una factura rechazada vuelve a pasar por aquí: los repuestos anteriores se reemplazan.
        order.ServiceOrderParts.Clear();
        foreach (var part in parts.Value)
            order.ServiceOrderParts.Add(part);

        order.MechanicId = request.AssignedMechanicId;
        order.WorkPerformed = request.DiagnosticNotes;
        _context.ServiceOrderReports.Add(new ServiceOrderReport
        {
            ServiceOrderId = order.Id,
            MechanicId = request.JefeTallerId,
            ReportText = request.DiagnosticNotes,
            EstimatedHours = request.EstimatedDurationHours,
            IsDiagnostic = true,
            // El informe guarda su propia lista: si el cliente rechaza la factura, el jefe corrige sobre ella.
            ReportParts = parts.Value
                .Select(p => new ServiceOrderReportPart { PartId = p.PartId, Quantity = p.Quantity, UnitPriceSnapshot = p.AppliedUnitPrice })
                .ToList()
        });

        await _context.NotifyOwnerAsync(order, "Diagnóstico listo",
            $"Terminamos de revisar tu vehículo {order.Vehicle!.DisplayName()}. En breve recibirás la factura.", cancellationToken);
        await _context.SaveChangesAsync(cancellationToken);
        return Result.Success();
    }

    private async Task<Result<List<ServiceOrderPart>>> PriceParts(
        List<OrderPartDto> required, CancellationToken cancellationToken)
    {
        var quantities = required.GroupBy(p => p.PartId).ToDictionary(g => g.Key, g => g.Sum(p => p.Quantity));
        var parts = await _context.Parts.Where(p => quantities.Keys.Contains(p.Id)).ToListAsync(cancellationToken);
        if (parts.Count != quantities.Count)
            return Result<List<ServiceOrderPart>>.Failure("Uno de los repuestos elegidos ya no está en el inventario.");

        var missing = parts.FirstOrDefault(p => p.Stock < quantities[p.Id]);
        if (missing is not null)
            return Result<List<ServiceOrderPart>>.Failure(
                $"No alcanza «{missing.Description}»: se necesitan {quantities[missing.Id]} y quedan {missing.Stock}.");

        return parts
            .Select(p => new ServiceOrderPart { PartId = p.Id, Quantity = quantities[p.Id], AppliedUnitPrice = p.UnitPrice })
            .ToList();
    }
}
