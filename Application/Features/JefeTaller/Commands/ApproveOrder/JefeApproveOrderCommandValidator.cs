using FluentValidation;

namespace Application.Features.JefeTaller.Commands.ApproveOrder;

public class JefeApproveOrderCommandValidator : AbstractValidator<JefeApproveOrderCommand>
{
    public JefeApproveOrderCommandValidator()
    {
        RuleFor(c => c.DiagnosticNotes).NotEmpty().WithMessage("Escribe el diagnóstico: qué se revisó y qué se necesita.");
        RuleFor(c => c.EstimatedDurationHours).GreaterThan(0).WithMessage("Las horas estimadas deben ser mayores que cero.");
        RuleForEach(c => c.RequiredParts)
            .Must(p => p.Quantity > 0).WithMessage("La cantidad de cada repuesto debe ser mayor que cero.");
    }
}
