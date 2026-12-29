using FluentValidation;

namespace Application.Features.Vehiculos.Commands.UpdateVehiculo;

public class UpdateVehiculoCommandValidator : AbstractValidator<UpdateVehiculoCommand>
{
    public UpdateVehiculoCommandValidator()
    {
        RuleFor(v => v.Placa).LicensePlate();
        RuleFor(v => v.Kilometraje).Mileage();
    }
}
