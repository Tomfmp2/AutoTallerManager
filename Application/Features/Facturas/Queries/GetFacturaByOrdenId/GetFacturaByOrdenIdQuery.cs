using Application.Abstractions;
using Application.Common;
using Application.Features.Facturas.DTOs;
using Domain.Entities;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Application.Features.Facturas.Queries.GetFacturaByOrdenId;

public record GetFacturaByOrdenIdQuery(int OrdenId) : IRequest<Result<FacturaDto>>;

public class GetFacturaByOrdenIdQueryHandler : IRequestHandler<GetFacturaByOrdenIdQuery, Result<FacturaDto>>
{
    private readonly IApplicationDbContext _db;

    public GetFacturaByOrdenIdQueryHandler(IApplicationDbContext db)
    {
        _db = db;
    }

    public async Task<Result<FacturaDto>> Handle(GetFacturaByOrdenIdQuery request, CancellationToken cancellationToken)
    {
        var invoice = await _db.Invoices
            .IncludeDetails()
            .AsNoTracking()
            .FirstOrDefaultAsync(i => i.ServiceOrderId == request.OrdenId, cancellationToken);
        return invoice is null
            ? Result<FacturaDto>.NotFound("Esta orden todavía no tiene factura.")
            : FacturaDto.From(invoice);
    }
}

internal static class InvoiceQueries
{
    /// <summary>Sin filtros: la factura de un vehículo o cliente dado de baja se sigue pudiendo consultar.</summary>
    public static IQueryable<Invoice> IncludeDetails(this IQueryable<Invoice> invoices) => invoices
        .IgnoreQueryFilters()
        .Include(i => i.Details)
        .Include(i => i.PaymentMethod)
        .Include(i => i.ServiceOrder)
            .ThenInclude(o => o!.Vehicle)
                .ThenInclude(v => v!.OwnerHistories)
                    .ThenInclude(h => h.Customer)
                        .ThenInclude(c => c!.Person)
        .Include(i => i.ServiceOrder)
            .ThenInclude(o => o!.Vehicle)
                .ThenInclude(v => v!.Model)
                    .ThenInclude(m => m!.Brand);
}
