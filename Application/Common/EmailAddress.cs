using System.Net.Mail;

namespace Application.Common;

/// <summary>Un correo partido como lo guarda la base: usuario y dominio, en minúsculas.</summary>
public readonly record struct EmailAddress(string User, string Domain)
{
    public static bool TryParse(string? text, out EmailAddress address)
    {
        address = default;
        if (!MailAddress.TryCreate(text?.Trim(), out var mail) || mail.Address != text!.Trim())
            return false;
        address = new EmailAddress(mail.User.ToLowerInvariant(), mail.Host.ToLowerInvariant());
        return true;
    }
}
