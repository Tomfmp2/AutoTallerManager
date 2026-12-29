using Application.Abstractions;
using Application.Common;
using Application.Features.Repuestos.DTOs;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Application.Features.Repuestos.Queries.GetRepuestoById;

public class GetRepuestoByIdQueryHandler : IRequestHandler<GetRepuestoByIdQuery, Result<RepuestoDto>>
{
    private readonly IApplicationDbContext _db;

    public GetRepuestoByIdQueryHandler(IApplicationDbContext db)
    {
        _db = db;
    }

    public async Task<Result<RepuestoDto>> Handle(GetRepuestoByIdQuery request, CancellationToken cancellationToken)
    {
        var part = await _db.Parts
            .Where(p => p.Id == request.Id)
            .Select(RepuestoDto.Projection)
            .FirstOrDefaultAsync(cancellationToken);
        return part is null ? Result<RepuestoDto>.NotFound("Repuesto no encontrado.") : part;
    }
}
