using Application.Abstractions;
using Application.Common;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Application.Features.OrdenesServicio.Queries.GetOrderReports;

public class ServiceOrderReportDto
{
    public int Id { get; set; }
    public string Texto { get; set; } = string.Empty;
    public bool EsDiagnostico { get; set; }
    public int? HorasEstimadas { get; set; }
    public DateTime Fecha { get; set; }
    public string Autor { get; set; } = string.Empty;
    public List<ReportPartDto> Repuestos { get; set; } = new();
}

public record ReportPartDto(int PartId, string Descripcion, int Cantidad, decimal PrecioUnitario);

/// <param name="CustomerUserId">Cliente que pregunta: solo ve lo de sus vehículos. Es null para el personal del taller.</param>
public record GetOrderReportsQuery(int ServiceOrderId, int? CustomerUserId) : IRequest<Result<List<ServiceOrderReportDto>>>;

public class GetOrderReportsQueryHandler : IRequestHandler<GetOrderReportsQuery, Result<List<ServiceOrderReportDto>>>
{
    private readonly IApplicationDbContext _db;

    public GetOrderReportsQueryHandler(IApplicationDbContext db)
    {
        _db = db;
    }

    public async Task<Result<List<ServiceOrderReportDto>>> Handle(GetOrderReportsQuery request, CancellationToken cancellationToken)
    {
        var orders = _db.ServiceOrders.Where(o => o.Id == request.ServiceOrderId);
        if (request.CustomerUserId is { } userId)
            orders = orders.Where(o => _db.OwnedVehicleIds(userId).Contains(o.VehicleId));
        if (!await orders.AnyAsync(cancellationToken))
            return Result<List<ServiceOrderReportDto>>.NotFound("Orden no encontrada.");

        // Sin filtros: el informe de un mecánico que ya no trabaja aquí conserva su nombre.
        return await _db.ServiceOrderReports
            .IgnoreQueryFilters()
            .Where(r => r.ServiceOrderId == request.ServiceOrderId)
            .OrderBy(r => r.CreatedAt)
            .Select(r => new ServiceOrderReportDto
            {
                Id = r.Id,
                Texto = r.ReportText,
                EsDiagnostico = r.IsDiagnostic,
                HorasEstimadas = r.EstimatedHours,
                Fecha = r.CreatedAt,
                Autor = r.Mechanic!.Person!.FirstName + " " + r.Mechanic.Person.LastName,
                Repuestos = r.ReportParts
                    .Select(p => new ReportPartDto(p.PartId, p.Part!.Description, p.Quantity, p.UnitPriceSnapshot))
                    .ToList()
            })
            .ToListAsync(cancellationToken);
    }
}
