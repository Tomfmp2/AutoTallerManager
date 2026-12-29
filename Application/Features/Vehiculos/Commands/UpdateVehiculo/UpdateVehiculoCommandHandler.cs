using Application.Abstractions;
using Application.Common;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Application.Features.Vehiculos.Commands.UpdateVehiculo;

public class UpdateVehiculoCommandHandler : IRequestHandler<UpdateVehiculoCommand, Result>
{
    private readonly IApplicationDbContext _db;

    public UpdateVehiculoCommandHandler(IApplicationDbContext db)
    {
        _db = db;
    }

    public async Task<Result> Handle(UpdateVehiculoCommand request, CancellationToken cancellationToken)
    {
        var vehicle = await _db.Vehicles.FirstOrDefaultAsync(v => v.Id == request.Id, cancellationToken);
        if (vehicle is null)
            return Result.NotFound("Vehículo no encontrado.");

        var plate = VehicleRegistration.Normalize(request.Placa);
        if (await _db.IsPlateTakenAsync(plate, vehicle.Id, cancellationToken))
            return Result.Failure($"La placa {plate} ya está registrada.");

        vehicle.LicensePlate = plate;
        vehicle.Mileage = request.Kilometraje;
        vehicle.Notes = request.Notas;
        await _db.SaveChangesAsync(cancellationToken);
        return Result.Success();
    }
}
