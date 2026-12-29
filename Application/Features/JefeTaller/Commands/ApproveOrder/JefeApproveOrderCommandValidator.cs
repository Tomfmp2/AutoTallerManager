using Domain.Rules;
using FluentValidation;

namespace Application.Features.JefeTaller.Commands.ApproveOrder;

public class JefeApproveOrderCommandValidator : AbstractValidator<JefeApproveOrderCommand>
{
    public JefeApproveOrderCommandValidator()
    {
        RuleFor(c => c.DiagnosticNotes).NotEmpty().WithMessage("Escribe el diagnóstico: qué se revisó y qué se necesita.");
        RuleFor(c => c.EstimatedDurationHours)
            .InclusiveBetween(1, WorkshopSchedule.MaxJobHours)
            .WithMessage($"Las horas de trabajo van de 1 a {WorkshopSchedule.MaxJobHours}.");
        RuleForEach(c => c.RequiredParts)
            .Must(p => p.Quantity > 0).WithMessage("La cantidad de cada repuesto debe ser mayor que cero.");
    }
}
