using Application.Abstractions;
using Application.Common;
using Application.Features.Vehiculos;
using Domain.Entities;
using FluentValidation;
using MediatR;
using Microsoft.EntityFrameworkCore;
using System.Text.Json.Serialization;

namespace Application.Features.Dashboard.Commands;

/// <summary>El cliente registra su propio vehículo.</summary>
public class RegisterClientVehicleCommand : IRequest<Result<int>>
{
    [JsonIgnore]
    public int UserId { get; set; }
    public int ModelId { get; set; }
    public int ColorId { get; set; }
    public int Anio { get; set; }
    public string? Placa { get; set; }
    public string? VIN { get; set; }
    public int Kilometraje { get; set; }
    public string? Notas { get; set; }
}

public class RegisterClientVehicleCommandValidator : AbstractValidator<RegisterClientVehicleCommand>
{
    public RegisterClientVehicleCommandValidator()
    {
        RuleFor(v => v.Placa).NotEmpty().WithMessage("Escribe la placa del vehículo.");
        RuleFor(v => v.Placa).LicensePlate();
        RuleFor(v => v.VIN).OptionalVin();
        RuleFor(v => v.Anio).VehicleYear();
        RuleFor(v => v.Kilometraje).Mileage();
    }
}

public class RegisterClientVehicleCommandHandler : IRequestHandler<RegisterClientVehicleCommand, Result<int>>
{
    private readonly IApplicationDbContext _db;

    public RegisterClientVehicleCommandHandler(IApplicationDbContext db)
    {
        _db = db;
    }

    public async Task<Result<int>> Handle(RegisterClientVehicleCommand request, CancellationToken cancellationToken)
    {
        var customerId = await _db.Customers
            .Where(c => _db.Users.Any(u => u.Id == request.UserId && u.PersonId == c.PersonId))
            .Select(c => (int?)c.Id)
            .FirstOrDefaultAsync(cancellationToken);
        if (customerId is null)
            return Result<int>.Failure("Tu cuenta no está registrada como cliente.");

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
        return await _db.RegisterVehicleAsync(vehicle, customerId.Value, cancellationToken);
    }
}
