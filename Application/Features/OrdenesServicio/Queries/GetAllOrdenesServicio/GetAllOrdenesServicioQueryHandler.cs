using Application.Abstractions;
using Application.Common;
using Application.Features.OrdenesServicio.DTOs;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Application.Features.OrdenesServicio.Queries.GetAllOrdenesServicio;

public class GetAllOrdenesServicioQueryHandler
    : IRequestHandler<GetAllOrdenesServicioQuery, Result<PagedResult<OrdenServicioDto>>>
{
    private readonly IApplicationDbContext _db;

    public GetAllOrdenesServicioQueryHandler(IApplicationDbContext db)
    {
        _db = db;
    }

    public async Task<Result<PagedResult<OrdenServicioDto>>> Handle(
        GetAllOrdenesServicioQuery request, CancellationToken cancellationToken)
    {
        var query = _db.ServiceOrders.AsNoTracking().IncludeDetails();
        if (request.Estados.Length > 0)
            query = query.Where(o => request.Estados.Contains(o.OrderStatus!.Name));
        if (request.MecanicoId is not null)
            query = query.Where(o => o.MechanicId == request.MecanicoId);
        if (!string.IsNullOrWhiteSpace(request.Search))
        {
            var search = request.Search.Trim().ToLower();
            query = query.Where(o =>
                (o.Vehicle!.LicensePlate != null && o.Vehicle.LicensePlate.ToLower().Contains(search)) ||
                o.Vehicle.OwnerHistories.Any(h => h.EndDate == null &&
                    (h.Customer!.Person!.FirstName + " " + h.Customer.Person.LastName).ToLower().Contains(search)));
        }

        var page = await query
            .OrderByDescending(o => o.EntryDate).ThenByDescending(o => o.Id)
            .ToPageAsync(request, cancellationToken);
        return new PagedResult<OrdenServicioDto>(
            page.Items.Select(OrdenServicioDto.From).ToList(), page.TotalCount, page.PageNumber, page.PageSize);
    }
}
