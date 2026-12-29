using FluentValidation;

namespace Application.Features.MechanicActions.Commands.SubmitInspectionReport;

public class SubmitInspectionReportCommandValidator : AbstractValidator<SubmitInspectionReportCommand>
{
    public SubmitInspectionReportCommandValidator()
    {
        RuleFor(c => c.DiagnosticText).NotEmpty().WithMessage("Escribe el diagnóstico.");
        RuleFor(c => c.EstimatedHours).GreaterThan(0).WithMessage("Las horas estimadas deben ser mayores que cero.");
        RuleForEach(c => c.Parts)
            .Must(p => p.Quantity > 0).WithMessage("La cantidad de cada repuesto debe ser mayor que cero.");
    }
}
