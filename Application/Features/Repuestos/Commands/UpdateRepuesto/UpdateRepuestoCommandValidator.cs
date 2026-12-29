using FluentValidation;

namespace Application.Features.Repuestos.Commands.UpdateRepuesto;

public class UpdateRepuestoCommandValidator : AbstractValidator<UpdateRepuestoCommand>
{
    public UpdateRepuestoCommandValidator()
    {
        RuleFor(v => v.Descripcion).NotEmpty().WithMessage("La descripción es requerida.");
        RuleFor(v => v.PrecioUnitario).GreaterThan(0).WithMessage("El precio unitario debe ser mayor a cero.");
        RuleFor(v => v.StockActual).GreaterThanOrEqualTo(0).WithMessage("Las existencias no pueden ser negativas.");
        RuleFor(v => v.StockMinimo).GreaterThanOrEqualTo(0).WithMessage("El mínimo no puede ser negativo.");
    }
}
