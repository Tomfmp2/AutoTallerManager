using Application.Abstractions;
using Application.Common;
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

public class JefeApproveOrderCommand : IRequest<Result<bool>>
{
    [JsonIgnore]
    public int JefeTallerId { get; set; }
    
    public int ServiceOrderId { get; set; }
    public int AssignedMechanicId { get; set; }
    public int EstimatedDurationHours { get; set; }
    public string DiagnosticNotes { get; set; } = string.Empty;
    public List<OrderPartDto> RequiredParts { get; set; } = new();
}

public class JefeApproveOrderCommandHandler : IRequestHandler<JefeApproveOrderCommand, Result<bool>>
{
    private readonly IApplicationDbContext _context;

    public JefeApproveOrderCommandHandler(IApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<Result<bool>> Handle(JefeApproveOrderCommand request, CancellationToken cancellationToken)
    {
        var order = await _context.ServiceOrders
            .Include(o => o.OrderStatus)
            .FirstOrDefaultAsync(o => o.Id == request.ServiceOrderId, cancellationToken);

        if (order == null) return Result<bool>.Failure("Orden no encontrada.");
        if (order.OrderStatus?.Name != "Pendiente" && order.OrderStatus?.Name != "EnRevision" && order.OrderStatus?.Name != "EsperandoAprobacion") return Result<bool>.Failure("La orden no esta en estado Pendiente o EnRevision.");

        var mechanic = await _context.Users
            .Include(u => u.UserRoles)
                .ThenInclude(ur => ur.Role)
            .FirstOrDefaultAsync(u => u.Id == request.AssignedMechanicId && u.IsActive, cancellationToken);

        if (mechanic == null || !mechanic.UserRoles.Any(ur => ur.Role.Name == "Mecanico"))
            return Result<bool>.Failure("Mecánico no válido.");

        var newStatus = await _context.OrderStatuses
            .FirstOrDefaultAsync(os => os.Name == "DiagnosticoCompletado", cancellationToken);

        if (newStatus == null) return Result<bool>.Failure("Estado 'DiagnosticoCompletado' no encontrado en el sistema.");

        // Asignar mecánico a la orden y actualizar estado
        order.MechanicId = request.AssignedMechanicId;
        order.OrderStatusId = newStatus.Id;
        order.LastModifiedAt = DateTime.UtcNow;

        _context.ServiceOrders.Update(order);

        // Crear reporte de diagnóstico
        var reportText = string.IsNullOrWhiteSpace(request.DiagnosticNotes)
            ? $"Diagnóstico por Jefe de Taller. Tiempo estimado: {request.EstimatedDurationHours}h."
            : request.DiagnosticNotes;

        var diagnosticReport = new ServiceOrderReport
        {
            ServiceOrderId = order.Id,
            CreatedAt = DateTime.UtcNow,
            MechanicId = request.JefeTallerId,
            ReportText = reportText,
            EstimatedHours = request.EstimatedDurationHours,
            IsDiagnostic = true
        };
        _context.ServiceOrderReports.Add(diagnosticReport);

        // Guardar también en WorkPerformed de la orden para fácil acceso
        order.WorkPerformed = reportText;

        // Agregar repuestos a la orden
        foreach (var partDto in request.RequiredParts)
        {
            var part = await _context.Parts.FirstOrDefaultAsync(p => p.Id == partDto.PartId, cancellationToken);
            if (part != null)
            {
                _context.ServiceOrderParts.Add(new ServiceOrderPart
                {
                    ServiceOrderId = order.Id,
                    PartId = part.Id,
                    Quantity = partDto.Quantity,
                    AppliedUnitPrice = part.UnitPrice
                });
            }
        }

        // Notificar al cliente
        var vehicle = await _context.Vehicles
            .Include(v => v.OwnerHistories)
            .FirstOrDefaultAsync(v => v.Id == order.VehicleId, cancellationToken);

        var currentOwner = vehicle?.OwnerHistories.FirstOrDefault(h => h.EndDate == null);
        if (currentOwner != null)
        {
            var customer = await _context.Customers.FindAsync(currentOwner.CustomerId);
            if (customer != null)
            {
                var clientUser = await _context.Users.FirstOrDefaultAsync(u => u.PersonId == customer.PersonId, cancellationToken);
                if (clientUser != null)
                {
                    _context.Notifications.Add(new Domain.Entities.Notification
                    {
                        UserId = clientUser.Id,
                        Title = "Revisión Completada",
                        Message = $"El diagnóstico de tu vehículo {vehicle!.LicensePlate ?? vehicle.VIN} ha concluido. Se ha generado la cotización.",
                        IsRead = false,
                        CreatedAt = DateTime.UtcNow
                    });
                }
            }
        }

        await _context.SaveChangesAsync(cancellationToken);
        return Result<bool>.Success(true);
    }
}
