using Application.Abstractions;
using Application.Common;
using MediatR;
using Microsoft.EntityFrameworkCore;
using System.Linq;

namespace Application.Features.Dashboard.Queries;

public class GetDashboardClientSummaryQuery : IRequest<Result<DashboardClientSummaryDto>>
{
    public int UserId { get; set; }
}

public class DashboardClientSummaryDto
{
    public ActiveRepairDto? ActiveRepair { get; set; }
    public List<AppointmentDto> UpcomingAppointments { get; set; } = new();
    public List<RecentHistoryDto> RecentHistory { get; set; } = new();
}

public class ActiveRepairDto
{
    public string VehicleInfo { get; set; } = string.Empty; // e.g. Toyota Corolla
    public string LicensePlate { get; set; } = string.Empty;
    public int ProgressPercentage { get; set; }
    public string Status { get; set; } = string.Empty; // e.g. EN REPARACIÓN
    public string CurrentWork { get; set; } = string.Empty;
    public string? EstimatedDelivery { get; set; }
    public DateTime? ActualStartDate { get; set; }
    public decimal? EstimatedHours { get; set; }
    public string? LatestReport { get; set; }
    public DateTime? LatestReportDate { get; set; }
}

public class AppointmentDto
{
    public int Id { get; set; }
    public string Title { get; set; } = string.Empty; // e.g. Revisión de 10,000 km
    public string Date { get; set; } = string.Empty;
}

public class RecentHistoryDto
{
    public int Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public string Date { get; set; } = string.Empty;
}

public class GetDashboardClientSummaryQueryHandler : IRequestHandler<GetDashboardClientSummaryQuery, Result<DashboardClientSummaryDto>>
{
    private readonly IApplicationDbContext _db;

    public GetDashboardClientSummaryQueryHandler(IApplicationDbContext db)
    {
        _db = db;
    }

    public async Task<Result<DashboardClientSummaryDto>> Handle(GetDashboardClientSummaryQuery request, CancellationToken cancellationToken)
    {
        // Find User -> Person -> Customer
        var user = await _db.Users
            .Include(u => u.Person)
            .FirstOrDefaultAsync(u => u.Id == request.UserId && u.IsActive, cancellationToken);
            
        if (user?.Person == null)
            return Result<DashboardClientSummaryDto>.Failure("Usuario no tiene perfil asociado.");

        // 1. Get the Customer associated with the PersonId
        var customer = await _db.Customers
            .FirstOrDefaultAsync(c => c.IsActive && c.PersonId == user.Person.Id, cancellationToken);

        if (customer == null)
        {
            // If the user doesn't have a Customer profile yet, return an empty dashboard
            return Result<DashboardClientSummaryDto>.Success(new DashboardClientSummaryDto());
        }

        // 2. Fetch Customer's active vehicles
        var vehicleIds = await _db.VehicleOwnerHistories
            .Where(h => h.CustomerId == customer.Id && h.EndDate == null)
            .Select(h => h.VehicleId)
            .ToListAsync(cancellationToken);

        // 3. Fetch Service Orders for those vehicles
        var serviceOrders = await _db.ServiceOrders
            .Include(so => so.Vehicle)
                .ThenInclude(v => v.Model)
                    .ThenInclude(m => m.Brand)
            .Include(so => so.OrderStatus)
            .Include(so => so.ServiceType)
            .Where(so => vehicleIds.Contains(so.VehicleId))
            .OrderByDescending(so => so.CreatedAt)
            .ToListAsync(cancellationToken);

        var serviceOrderIds = serviceOrders.Select(so => so.Id).ToList();
        var allReports = await _db.ServiceOrderReports
            .Where(r => serviceOrderIds.Contains(r.ServiceOrderId))
            .ToListAsync(cancellationToken);

        var dto = new DashboardClientSummaryDto();

        // Active Repair: First order that is NOT completed (assuming Completed/Delivered are certain states)
        var activeOrder = serviceOrders.FirstOrDefault(so => so.OrderStatus.Name != "Finalizado" && so.OrderStatus.Name != "Entregado" && so.OrderStatus.Name != "Completada");
        if (activeOrder != null)
        {
            int progress = activeOrder.OrderStatus.Name switch
            {
                "Pendiente" => 5,
                "Programada" => 10,
                "DiagnosticoCompletado" => 25,
                "EsperandoAprobacionCliente" => 35,
                "EsperandoPago" => 40,
                "EnProceso" => 60,
                "EnEsperaPiezas" => 65,
                "Completada" => 95,
                "Entregada" => 100,
                _ => 30
            };

            var brandName = activeOrder.Vehicle.Model?.Brand?.BrandName ?? "Vehículo";
            var modelName = activeOrder.Vehicle.Model?.ModelName ?? "";

            var orderReports = allReports.Where(r => r.ServiceOrderId == activeOrder.Id).ToList();
            var diagnostic = orderReports.FirstOrDefault(r => r.IsDiagnostic);
            var mechanicReport = orderReports.Where(r => !r.IsDiagnostic).OrderByDescending(r => r.CreatedAt).FirstOrDefault();

            dto.ActiveRepair = new ActiveRepairDto
            {
                VehicleInfo = $"{brandName} {modelName}".Trim(),
                LicensePlate = activeOrder.Vehicle.LicensePlate ?? "S/N",
                ProgressPercentage = progress,
                Status = activeOrder.OrderStatus.Name.ToUpper(),
                CurrentWork = diagnostic?.ReportText ?? activeOrder.WorkPerformed ?? activeOrder.ServiceType?.Name ?? "Servicio General",
                EstimatedDelivery = activeOrder.EstimatedDeliveryDate?.ToString("dd/MM/yyyy HH:mm") ?? "No asignada",
                ActualStartDate = activeOrder.ActualStartDate,
                EstimatedHours = diagnostic?.EstimatedHours,
                LatestReport = mechanicReport?.ReportText,
                LatestReportDate = mechanicReport?.CreatedAt
            };
        }

        // Upcoming Appointments (ScheduledDate > Now and Status == Pendiente)
        var upcoming = serviceOrders
            .Where(so => so.OrderStatus.Name == "Pendiente" && so.ScheduledDate > DateTime.UtcNow)
            .OrderBy(so => so.ScheduledDate)
            .Take(3)
            .ToList();

        dto.UpcomingAppointments = upcoming.Select(so => new AppointmentDto
        {
            Id = so.Id,
            Title = so.ServiceType?.Name ?? "Cita de servicio",
            Date = so.ScheduledDate?.ToString("dd/MM/yyyy") ?? ""
        }).ToList();

        // Recent History (Status == Finalizado or Entregado)
        var history = serviceOrders
            .Where(so => so.OrderStatus.Name == "Finalizado" || so.OrderStatus.Name == "Entregado" || so.OrderStatus.Name == "Completada")
            .OrderByDescending(so => so.ActualDeliveryDate ?? so.LastModifiedAt ?? so.CreatedAt)
            .Take(5)
            .ToList();

        dto.RecentHistory = history.Select(so => new RecentHistoryDto
        {
            Id = so.Id,
            Title = so.ServiceType?.Name ?? "Servicio Completado",
            Description = so.WorkPerformed ?? "Servicio completado satisfactoriamente.",
            Date = (so.ActualDeliveryDate ?? so.CreatedAt).ToString("dd/MM/yyyy")
        }).ToList();

        return Result<DashboardClientSummaryDto>.Success(dto);
    }
}
