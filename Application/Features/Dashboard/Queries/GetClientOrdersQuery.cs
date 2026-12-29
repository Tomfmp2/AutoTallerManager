using Application.Abstractions;
using Application.Common;
using Application.Features.OrdenesServicio.DTOs;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Application.Features.Dashboard.Queries;

/// <summary>Todas las órdenes de los vehículos del cliente, de la más reciente a la más antigua.</summary>
public record GetClientOrdersQuery(int UserId) : IRequest<Result<List<OrdenServicioDto>>>;

public class GetClientOrdersQueryHandler : IRequestHandler<GetClientOrdersQuery, Result<List<OrdenServicioDto>>>
{
    private readonly IApplicationDbContext _db;

    public GetClientOrdersQueryHandler(IApplicationDbContext db)
    {
        _db = db;
    }

    public async Task<Result<List<OrdenServicioDto>>> Handle(GetClientOrdersQuery request, CancellationToken cancellationToken)
    {
        var orders = await _db.ServiceOrders
            .Where(o => _db.OwnedVehicleIds(request.UserId).Contains(o.VehicleId))
            .IncludeDetails()
            .AsNoTracking()
            .OrderByDescending(o => o.EntryDate)
            .ThenByDescending(o => o.Id)
            .ToListAsync(cancellationToken);
        return orders.Select(OrdenServicioDto.From).ToList();
    }
}
