using Application.Abstractions;
using Application.Common;
using Domain.Constants;
using Domain.Entities;
using MediatR;
using Microsoft.EntityFrameworkCore;
using System.Text.Json.Serialization;

namespace Application.Features.MechanicActions.Commands.SubmitInspectionReport;

/// <summary>El mecánico envía su diagnóstico al jefe de taller. Solo se puede con la cita confirmada.</summary>
public class SubmitInspectionReportCommand : IRequest<Result<int>>
{
    [JsonIgnore]
    public int MechanicId { get; set; }
    [JsonIgnore]
    public int ServiceOrderId { get; set; }
    public string DiagnosticText { get; set; } = string.Empty;
    public int EstimatedHours { get; set; }
    public List<ReportPartDto> Parts { get; set; } = new();
}

public class ReportPartDto
{
    public int PartId { get; set; }
    public int Quantity { get; set; }
}

public class SubmitInspectionReportCommandHandler : IRequestHandler<SubmitInspectionReportCommand, Result<int>>
{
    private readonly IApplicationDbContext _context;

    public SubmitInspectionReportCommandHandler(IApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<Result<int>> Handle(SubmitInspectionReportCommand request, CancellationToken cancellationToken)
    {
        var found = await _context.FindAssignedOrderAsync(request.ServiceOrderId, request.MechanicId, cancellationToken);
        if (found.IsFailure)
            return Result<int>.From(found);

        var order = found.Value;
        var moved = await _context.MoveToAsync(order, OrderStatusNames.UnderReview, cancellationToken);
        if (moved.IsFailure)
            return Result<int>.From(moved);

        var quantities = request.Parts.GroupBy(p => p.PartId).ToDictionary(g => g.Key, g => g.Sum(p => p.Quantity));
        var parts = await _context.Parts.Where(p => quantities.Keys.Contains(p.Id)).ToListAsync(cancellationToken);
        if (parts.Count != quantities.Count)
            return Result<int>.Failure("Uno de los repuestos elegidos ya no está en el inventario.");

        var report = new ServiceOrderReport
        {
            ServiceOrderId = order.Id,
            MechanicId = request.MechanicId,
            ReportText = request.DiagnosticText,
            EstimatedHours = request.EstimatedHours,
            IsDiagnostic = true,
            ReportParts = parts
                .Select(p => new ServiceOrderReportPart { PartId = p.Id, Quantity = quantities[p.Id], UnitPriceSnapshot = p.UnitPrice })
                .ToList()
        };
        _context.ServiceOrderReports.Add(report);
        order.WorkPerformed = request.DiagnosticText;

        await _context.SaveChangesAsync(cancellationToken);
        return Result<int>.Success(report.Id);
    }
}
