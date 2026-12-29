using Application.Abstractions;
using Application.Common;
using Application.Features.Facturas.DTOs;
using Application.Features.Facturas.Queries.GetFacturaByOrdenId;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Application.Features.Facturas.Queries.GetFacturasCliente;

/// <summary>Facturas de los vehículos del cliente, de la más reciente a la más antigua.</summary>
public record GetFacturasClienteQuery(int UserId) : IRequest<Result<List<FacturaDto>>>;

public class GetFacturasClienteQueryHandler : IRequestHandler<GetFacturasClienteQuery, Result<List<FacturaDto>>>
{
    private readonly IApplicationDbContext _db;

    public GetFacturasClienteQueryHandler(IApplicationDbContext db)
    {
        _db = db;
    }

    public async Task<Result<List<FacturaDto>>> Handle(GetFacturasClienteQuery request, CancellationToken cancellationToken)
    {
        var invoices = await _db.Invoices
            .Where(i => _db.OwnedVehicleIds(request.UserId).Contains(i.ServiceOrder!.VehicleId))
            .IncludeDetails()
            .AsNoTracking()
            .OrderByDescending(i => i.InvoiceDate)
            .ToListAsync(cancellationToken);
        return invoices.Select(FacturaDto.From).ToList();
    }
}
