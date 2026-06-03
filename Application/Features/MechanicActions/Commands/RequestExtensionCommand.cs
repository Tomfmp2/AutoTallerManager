using Application.Abstractions;
using Application.Common;
using Domain.Entities;
using MediatR;
using Microsoft.EntityFrameworkCore;
using System.Text.Json.Serialization;

namespace Application.Features.MechanicActions.Commands.RequestExtension;

public class RequestExtensionCommand : IRequest<Result<bool>>
{
    [JsonIgnore]
    public int MechanicId { get; set; }
    public int ServiceOrderId { get; set; }
    public int ExtraHours { get; set; }
    public string Reason { get; set; } = string.Empty;
}

public class RequestExtensionCommandHandler : IRequestHandler<RequestExtensionCommand, Result<bool>>
{
    private readonly IApplicationDbContext _context;

    public RequestExtensionCommandHandler(IApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<Result<bool>> Handle(RequestExtensionCommand request, CancellationToken cancellationToken)
    {
        var order = await _context.ServiceOrders
            .FirstOrDefaultAsync(o => o.Id == request.ServiceOrderId && o.MechanicId == request.MechanicId, cancellationToken);

        if (order == null) return Result<bool>.Failure("Orden no encontrada o no asignada a ti.");
        
        if (order.ActualStartDate == null)
            return Result<bool>.Failure("El mantenimiento no ha sido iniciado.");

        if (request.ExtraHours <= 0)
            return Result<bool>.Failure("Debes solicitar al menos 1 hora adicional.");

        // Buscar el reporte original de diagnóstico para sumarle horas
        var diagnosticReport = await _context.ServiceOrderReports
            .Where(r => r.ServiceOrderId == order.Id && r.IsDiagnostic)
            .OrderByDescending(r => r.CreatedAt)
            .FirstOrDefaultAsync(cancellationToken);

        if (diagnosticReport != null)
        {
            diagnosticReport.EstimatedHours = (diagnosticReport.EstimatedHours ?? 0) + request.ExtraHours;
            _context.ServiceOrderReports.Update(diagnosticReport);
        }

        // Crear reporte de aplazamiento
        var extensionReport = new ServiceOrderReport
        {
            ServiceOrderId = order.Id,
            MechanicId = request.MechanicId,
            ReportText = $"[EXTENSIÓN DE TIEMPO: +{request.ExtraHours}h] {request.Reason}",
            IsDiagnostic = false,
            CreatedAt = DateTime.UtcNow
        };
        _context.ServiceOrderReports.Add(extensionReport);
        
        // Notificar al Jefe de Taller si es necesario, o al Recepcionista. (Opcional, omitido para simplificar).

        await _context.SaveChangesAsync(cancellationToken);

        return Result<bool>.Success(true);
    }
}
