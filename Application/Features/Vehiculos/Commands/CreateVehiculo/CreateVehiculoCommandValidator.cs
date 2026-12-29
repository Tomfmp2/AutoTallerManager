using FluentValidation;

namespace Application.Features.Vehiculos.Commands.CreateVehiculo;

public class CreateVehiculoCommandValidator : AbstractValidator<CreateVehiculoCommand>
{
    public CreateVehiculoCommandValidator()
    {
        RuleFor(v => v.Placa).LicensePlate();
        RuleFor(v => v.VIN).OptionalVin();
        RuleFor(v => v.Anio).VehicleYear();
        RuleFor(v => v.Kilometraje).Mileage();
    }
}
