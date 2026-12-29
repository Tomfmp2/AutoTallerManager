using Application.Abstractions;
using Application.Common;
using Application.Features.Vehiculos.DTOs;
using MediatR;

namespace Application.Features.Vehiculos.Queries.GetAllVehiculos;

public class GetAllVehiculosQueryHandler : IRequestHandler<GetAllVehiculosQuery, Result<PagedResult<VehiculoDto>>>
{
    private readonly IApplicationDbContext _db;

    public GetAllVehiculosQueryHandler(IApplicationDbContext db)
    {
        _db = db;
    }

    public async Task<Result<PagedResult<VehiculoDto>>> Handle(GetAllVehiculosQuery request, CancellationToken cancellationToken)
    {
        var vehicles = _db.Vehicles.AsQueryable();
        if (request.PropietarioId is { } ownerId)
            vehicles = vehicles.Where(v => v.OwnerHistories.Any(h => h.EndDate == null && h.CustomerId == ownerId));
        if (!string.IsNullOrWhiteSpace(request.Search))
        {
            var search = request.Search.Trim().ToLower();
            vehicles = vehicles.Where(v =>
                (v.LicensePlate != null && v.LicensePlate.ToLower().Contains(search)) ||
                (v.VIN != null && v.VIN.ToLower().Contains(search)) ||
                v.OwnerHistories.Any(h => h.EndDate == null &&
                    (h.Customer!.Person!.FirstName + " " + h.Customer.Person.LastName).ToLower().Contains(search)));
        }

        return await vehicles
            .OrderByDescending(v => v.CreatedAt).ThenByDescending(v => v.Id)
            .Select(VehiculoDto.Projection)
            .ToPageAsync(request, cancellationToken);
    }
}
