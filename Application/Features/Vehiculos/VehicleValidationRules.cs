using FluentValidation;

namespace Application.Features.Vehiculos;

internal static class VehicleValidationRules
{
    private const int VinLength = 17;

    public static void OptionalVin<T>(this IRuleBuilder<T, string?> rule) =>
        rule.Must(vin => VehicleRegistration.Normalize(vin) is not { } code || code.Length == VinLength)
            .WithMessage($"El VIN debe tener {VinLength} caracteres.");

    public static void VehicleYear<T>(this IRuleBuilder<T, int> rule) =>
        rule.Must(year => year >= 1900 && year <= DateTime.UtcNow.Year + 1)
            .WithMessage(_ => $"El año debe estar entre 1900 y {DateTime.UtcNow.Year + 1}.");

    public static void Mileage<T>(this IRuleBuilder<T, int> rule) =>
        rule.GreaterThanOrEqualTo(0).WithMessage("El kilometraje no puede ser negativo.");

    public static void LicensePlate<T>(this IRuleBuilder<T, string?> rule) =>
        rule.MaximumLength(15).WithMessage("La placa es demasiado larga.");
}
