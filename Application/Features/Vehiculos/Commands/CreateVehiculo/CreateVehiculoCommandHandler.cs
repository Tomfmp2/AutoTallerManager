using Application.Abstractions;
using Application.Common;
using Domain.Entities;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Application.Features.Vehiculos.Commands.CreateVehiculo;

public class CreateVehiculoCommandHandler : IRequestHandler<CreateVehiculoCommand, Result<int>>
{
    private readonly IApplicationDbContext _db;

    public CreateVehiculoCommandHandler(IApplicationDbContext db)
    {
        _db = db;
    }

    public async Task<Result<int>> Handle(CreateVehiculoCommand request, CancellationToken cancellationToken)
    {
        if (!await _db.Customers.AnyAsync(c => c.Id == request.CustomerId, cancellationToken))
            return Result<int>.NotFound("Cliente no encontrado.");

        var vehicle = new Vehicle
        {
            ModelId = request.ModelId,
            ColorId = request.ColorId,
            LicensePlate = request.Placa,
            VIN = request.VIN,
            Year = request.Anio,
            Mileage = request.Kilometraje,
            Notes = request.Notas
        };
        return await _db.RegisterVehicleAsync(vehicle, request.CustomerId, cancellationToken);
    }
}
