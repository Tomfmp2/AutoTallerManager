using Application.Abstractions;
using Application.Common;
using Domain.Constants;
using Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace Application.Features.Usuarios;

internal record NewAccount(
    string FirstName, string LastName, string Email, string? Phone, string PasswordHash, string RoleName,
    DateTime? DateOfBirth = null, IReadOnlyCollection<int>? SpecialtyIds = null, bool EmailVerified = false);

/// <summary>Crea la cuenta con su persona. La comparten el registro público, el de Google y el del personal.</summary>
internal static class AccountRegistration
{
    public static async Task<Result<int>> RegisterAccountAsync(
        this IApplicationDbContext db, NewAccount account, CancellationToken cancellationToken)
    {
        var person = await db.CreatePersonAsync(account.FirstName, account.LastName, account.Email, account.Phone, cancellationToken);
        if (person.IsFailure)
            return Result<int>.From(person);
        person.Value.Emails.Single().IsVerified = account.EmailVerified;
        if (account.DateOfBirth is { } birth)
            person.Value.DateOfBirth = DateTime.SpecifyKind(birth.Date, DateTimeKind.Utc);

        var role = await db.Roles.FirstOrDefaultAsync(r => r.Name == account.RoleName, cancellationToken);
        if (role is null)
            return Result<int>.Failure("El rol no existe.");

        var user = new User
        {
            Person = person.Value,
            PasswordHash = account.PasswordHash,
            UserRoles = { new UserRole { Role = role } }
        };
        db.Users.Add(user);

        if (role.Name == RoleNames.Customer)
            db.Customers.Add(new Customer { Person = person.Value });
        if (role.Name == RoleNames.Mechanic)
            foreach (var id in (account.SpecialtyIds ?? []).Distinct())
                user.UserSpecialties.Add(new UserSpecialty { MechanicSpecialtyId = id });

        await db.SaveChangesAsync(cancellationToken);
        return Result<int>.Success(user.Id);
    }

    /// <summary>Prepara una persona con correo y teléfono que nadie más use. No guarda.</summary>
    public static async Task<Result<Person>> CreatePersonAsync(
        this IApplicationDbContext db, string firstName, string lastName, string email, string? phone, CancellationToken cancellationToken)
    {
        if (!EmailAddress.TryParse(email, out var address))
            return Result<Person>.Failure("El correo no tiene un formato válido.");

        // Las cuentas desactivadas también ocupan su correo y su teléfono.
        var emailTaken = await db.PersonEmails.IgnoreQueryFilters().AnyAsync(e =>
            e.EmailUser.ToLower() == address.User && e.EmailDomain!.Domain.ToLower() == address.Domain, cancellationToken);
        if (emailTaken)
            return Result<Person>.Failure("Ese correo ya tiene una cuenta.");

        phone = string.IsNullOrWhiteSpace(phone) ? null : phone.Trim();
        if (phone is not null && await db.IsPhoneTakenAsync(phone, null, cancellationToken))
            return Result<Person>.Failure("Ese teléfono ya está registrado.");

        var domain = await db.EmailDomains.IgnoreQueryFilters()
            .FirstOrDefaultAsync(d => d.Domain.ToLower() == address.Domain, cancellationToken) ?? new EmailDomain { Domain = address.Domain };

        return new Person
        {
            FirstName = firstName.Trim(),
            LastName = lastName.Trim(),
            Phone = phone,
            Emails = { new PersonEmail { EmailUser = address.User, EmailDomain = domain, IsPrimary = true } }
        };
    }

    public static Task<bool> IsPhoneTakenAsync(
        this IApplicationDbContext db, string phone, int? exceptPersonId, CancellationToken cancellationToken) =>
        db.Persons.IgnoreQueryFilters().AnyAsync(p => p.Phone == phone && p.Id != exceptPersonId, cancellationToken);
}
