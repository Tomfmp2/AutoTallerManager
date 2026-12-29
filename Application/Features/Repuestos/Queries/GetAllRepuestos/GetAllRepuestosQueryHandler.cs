using Application.Abstractions;
using Application.Common;
using Application.Features.Repuestos.DTOs;
using MediatR;

namespace Application.Features.Repuestos.Queries.GetAllRepuestos;

public class GetAllRepuestosQueryHandler : IRequestHandler<GetAllRepuestosQuery, Result<PagedResult<RepuestoDto>>>
{
    private readonly IApplicationDbContext _db;

    public GetAllRepuestosQueryHandler(IApplicationDbContext db)
    {
        _db = db;
    }

    public async Task<Result<PagedResult<RepuestoDto>>> Handle(GetAllRepuestosQuery request, CancellationToken cancellationToken)
    {
        var parts = _db.Parts.AsQueryable();
        if (request.SoloBajoMinimo)
            parts = parts.Where(p => p.Stock <= p.MinimumStock);
        if (!string.IsNullOrWhiteSpace(request.Search))
        {
            var search = request.Search.Trim().ToLower();
            parts = parts.Where(p =>
                p.Code.ToLower().Contains(search) ||
                p.Description.ToLower().Contains(search) ||
                (p.PartBrand != null && p.PartBrand.ToLower().Contains(search)));
        }

        return await parts.OrderBy(p => p.Code).Select(RepuestoDto.Projection).ToPageAsync(request, cancellationToken);
    }
}
