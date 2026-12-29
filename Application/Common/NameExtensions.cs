using Domain.Entities;

namespace Application.Common;

public static class NameExtensions
{
    public static string FullName(this Person? person) =>
        person is null ? string.Empty : $"{person.FirstName} {person.LastName}".Trim();

    public static string? PrimaryEmail(this Person? person)
    {
        var email = person?.Emails.OrderByDescending(e => e.IsPrimary).FirstOrDefault();
        return email is null ? null : $"{email.EmailUser}@{email.EmailDomain?.Domain}";
    }

    public static Customer? CurrentOwner(this Vehicle? vehicle) =>
        vehicle?.OwnerHistories.FirstOrDefault(h => h.EndDate is null)?.Customer;

    /// <summary>Marca y modelo.</summary>
    public static string ModelName(this Vehicle? vehicle) =>
        $"{vehicle?.Model?.Brand?.BrandName} {vehicle?.Model?.ModelName}".Trim();
}
