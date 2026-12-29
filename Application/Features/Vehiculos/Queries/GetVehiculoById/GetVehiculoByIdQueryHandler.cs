using Application.Abstractions;
using Application.Common;
using Application.Features.Vehiculos.DTOs;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Application.Features.Vehiculos.Queries.GetVehiculoById;

public class GetVehiculoByIdQueryHandler : IRequestHandler<GetVehiculoByIdQuery, Result<VehiculoDto>>
{
    private readonly IApplicationDbContext _db;

    public GetVehiculoByIdQueryHandler(IApplicationDbContext db)
    {
        _db = db;
    }

    public async Task<Result<VehiculoDto>> Handle(GetVehiculoByIdQuery request, CancellationToken cancellationToken)
    {
        var vehicle = await _db.Vehicles
            .Where(v => v.Id == request.Id)
            .Select(VehiculoDto.Projection)
            .FirstOrDefaultAsync(cancellationToken);
        return vehicle is null ? Result<VehiculoDto>.NotFound("Vehículo no encontrado.") : vehicle;
    }
}
