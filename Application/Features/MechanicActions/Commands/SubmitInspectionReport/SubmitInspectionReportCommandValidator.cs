using Domain.Rules;
using FluentValidation;

namespace Application.Features.MechanicActions.Commands.SubmitInspectionReport;

public class SubmitInspectionReportCommandValidator : AbstractValidator<SubmitInspectionReportCommand>
{
    public SubmitInspectionReportCommandValidator()
    {
        RuleFor(c => c.DiagnosticText).NotEmpty().WithMessage("Escribe el diagnóstico.");
        RuleFor(c => c.EstimatedHours)
            .InclusiveBetween(1, WorkshopSchedule.MaxJobHours)
            .WithMessage($"Las horas de trabajo van de 1 a {WorkshopSchedule.MaxJobHours}.");
        RuleForEach(c => c.Parts)
            .Must(p => p.Quantity > 0).WithMessage("La cantidad de cada repuesto debe ser mayor que cero.");
    }
}
