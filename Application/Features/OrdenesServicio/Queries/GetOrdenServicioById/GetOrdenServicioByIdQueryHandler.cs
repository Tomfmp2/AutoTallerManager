using Application.Abstractions;
using Application.Common;
using Application.Features.OrdenesServicio.DTOs;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Application.Features.OrdenesServicio.Queries.GetOrdenServicioById;

public class GetOrdenServicioByIdQueryHandler : IRequestHandler<GetOrdenServicioByIdQuery, Result<OrdenServicioDto>>
{
    private readonly IApplicationDbContext _db;

    public GetOrdenServicioByIdQueryHandler(IApplicationDbContext db)
    {
        _db = db;
    }

    public async Task<Result<OrdenServicioDto>> Handle(GetOrdenServicioByIdQuery request, CancellationToken cancellationToken)
    {
        var order = await _db.ServiceOrders
            .IncludeDetails()
            .AsNoTracking()
            .FirstOrDefaultAsync(o => o.Id == request.Id, cancellationToken);
        return order is null ? Result<OrdenServicioDto>.NotFound("Orden no encontrada.") : OrdenServicioDto.From(order);
    }
}
