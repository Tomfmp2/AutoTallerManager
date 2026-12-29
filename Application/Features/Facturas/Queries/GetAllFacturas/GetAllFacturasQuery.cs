using Application.Abstractions;
using Application.Common;
using Application.Features.Facturas.DTOs;
using Application.Features.Facturas.Queries.GetFacturaByOrdenId;
using Domain.Constants;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Application.Features.Facturas.Queries.GetAllFacturas;

/// <summary>Facturas con el total de lo cobrado y de lo que falta por cobrar en la misma búsqueda.</summary>
public class GetAllFacturasQuery : PagedQuery, IRequest<Result<FacturasDto>>
{
    public string? Estado { get; set; }
    /// <summary>Número de factura, placa o cliente.</summary>
    public string? Search { get; set; }
}

public record FacturasDto(PagedResult<FacturaDto> Facturas, decimal Cobrado, decimal PorCobrar);

public class GetAllFacturasQueryHandler : IRequestHandler<GetAllFacturasQuery, Result<FacturasDto>>
{
    private readonly IApplicationDbContext _db;

    public GetAllFacturasQueryHandler(IApplicationDbContext db)
    {
        _db = db;
    }

    public async Task<Result<FacturasDto>> Handle(GetAllFacturasQuery request, CancellationToken cancellationToken)
    {
        var invoices = _db.Invoices.IgnoreQueryFilters();
        if (!string.IsNullOrWhiteSpace(request.Search))
        {
            var search = request.Search.Trim().ToLower();
            invoices = invoices.Where(i =>
                i.InvoiceNumber.ToLower().Contains(search) ||
                (i.ServiceOrder!.Vehicle!.LicensePlate != null && i.ServiceOrder.Vehicle.LicensePlate.ToLower().Contains(search)) ||
                i.ServiceOrder.Vehicle.OwnerHistories.Any(h => h.EndDate == null &&
                    (h.Customer!.Person!.FirstName + " " + h.Customer.Person.LastName).ToLower().Contains(search)));
        }

        var collected = await invoices
            .Where(i => i.PaymentStatus == InvoiceStatusNames.Paid)
            .SumAsync(i => i.Total, cancellationToken);
        var receivable = await invoices
            .Where(i => i.PaymentStatus == InvoiceStatusNames.Approved)
            .SumAsync(i => i.Total, cancellationToken);

        if (!string.IsNullOrWhiteSpace(request.Estado))
            invoices = invoices.Where(i => i.PaymentStatus == request.Estado);

        var page = await invoices
            .IncludeDetails()
            .AsNoTracking()
            .OrderByDescending(i => i.InvoiceDate).ThenByDescending(i => i.Id)
            .ToPageAsync(request, cancellationToken);
        return new FacturasDto(
            new PagedResult<FacturaDto>(page.Items.Select(FacturaDto.From).ToList(), page.TotalCount, page.PageNumber, page.PageSize),
            collected,
            receivable);
    }
}
