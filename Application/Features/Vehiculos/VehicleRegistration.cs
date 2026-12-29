using Application.Abstractions;
using Application.Common;
using Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace Application.Features.Vehiculos;

/// <summary>Registro de un vehículo con su dueño. Lo comparten el cliente y recepción.</summary>
internal static class VehicleRegistration
{
    public static string? Normalize(string? code) =>
        string.IsNullOrWhiteSpace(code) ? null : code.Replace(" ", string.Empty).ToUpperInvariant();

    public static async Task<Result<int>> RegisterVehicleAsync(
        this IApplicationDbContext db, Vehicle vehicle, int customerId, CancellationToken cancellationToken)
    {
        vehicle.LicensePlate = Normalize(vehicle.LicensePlate);
        vehicle.VIN = Normalize(vehicle.VIN);

        if (await db.IsPlateTakenAsync(vehicle.LicensePlate, null, cancellationToken))
            return Result<int>.Failure($"La placa {vehicle.LicensePlate} ya está registrada.");
        if (vehicle.VIN is not null && await db.Vehicles.IgnoreQueryFilters().AnyAsync(v => v.VIN == vehicle.VIN, cancellationToken))
            return Result<int>.Failure($"El VIN {vehicle.VIN} ya está registrado.");
        if (!await db.VehicleModels.AnyAsync(m => m.Id == vehicle.ModelId, cancellationToken))
            return Result<int>.Failure("El modelo elegido no existe.");
        if (!await db.VehicleColors.AnyAsync(c => c.Id == vehicle.ColorId, cancellationToken))
            return Result<int>.Failure("El color elegido no existe.");

        vehicle.OwnerHistories.Add(new VehicleOwnerHistory { CustomerId = customerId, StartDate = DateTime.UtcNow });
        db.Vehicles.Add(vehicle);
        await db.SaveChangesAsync(cancellationToken);
        return vehicle.Id;
    }

    public static async Task<bool> IsPlateTakenAsync(
        this IApplicationDbContext db, string? plate, int? exceptVehicleId, CancellationToken cancellationToken) =>
        plate is not null &&
        await db.Vehicles.IgnoreQueryFilters().AnyAsync(v => v.LicensePlate == plate && v.Id != exceptVehicleId, cancellationToken);
}
