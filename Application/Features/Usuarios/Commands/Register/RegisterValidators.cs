using FluentValidation;

namespace Application.Features.Usuarios.Commands.Register;

internal static class AccountRules
{
    public const int MinimumPasswordLength = 8;

    public static void PersonName<T>(this IRuleBuilder<T, string> rule, string field) =>
        rule.NotEmpty().WithMessage($"Escribe {field}.").MaximumLength(80).WithMessage("El nombre es demasiado largo.");

    public static void NewPassword<T>(this IRuleBuilder<T, string> rule) =>
        rule.NotEmpty().WithMessage("Escribe una contraseña.")
            .MinimumLength(MinimumPasswordLength).WithMessage($"La contraseña debe tener al menos {MinimumPasswordLength} caracteres.");
}

public class PublicRegisterCommandValidator : AbstractValidator<PublicRegisterCommand>
{
    public PublicRegisterCommandValidator()
    {
        RuleFor(c => c.FirstName).PersonName("tu nombre");
        RuleFor(c => c.LastName).PersonName("tu apellido");
        RuleFor(c => c.Phone).NotEmpty().WithMessage("Escribe tu teléfono.");
        RuleFor(c => c.Password).NewPassword();
        RuleFor(c => c.DateOfBirth).LessThan(_ => DateTime.UtcNow).WithMessage("La fecha de nacimiento no es válida.");
    }
}

public class RegisterCommandValidator : AbstractValidator<RegisterCommand>
{
    public RegisterCommandValidator()
    {
        RuleFor(c => c.FirstName).PersonName("el nombre");
        RuleFor(c => c.LastName).PersonName("el apellido");
        RuleFor(c => c.Password).NewPassword();
    }
}
