using Application.Abstractions;
using Application.Common;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Application.Features.Vehiculos.Commands.DeleteVehiculo;

public class DeleteVehiculoCommandHandler : IRequestHandler<DeleteVehiculoCommand, Result>
{
    private readonly IApplicationDbContext _db;

    public DeleteVehiculoCommandHandler(IApplicationDbContext db)
    {
        _db = db;
    }

    public async Task<Result> Handle(DeleteVehiculoCommand request, CancellationToken cancellationToken)
    {
        var vehicle = await _db.Vehicles
            .FirstOrDefaultAsync(v => v.Id == request.Id, cancellationToken);

        if (vehicle is null)
            return Result.NotFound($"No se encontró el vehículo con ID {request.Id}.");

        if (await _db.ServiceOrders.AnyAsync(o => o.VehicleId == vehicle.Id && !o.OrderStatus!.IsFinal, cancellationToken))
            return Result.Failure("El vehículo tiene una orden abierta. Ciérrala antes de darlo de baja.");

        vehicle.IsActive = false;
        await _db.SaveChangesAsync(cancellationToken);
        return Result.Success();
    }
}
