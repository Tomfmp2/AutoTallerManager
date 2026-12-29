namespace Application.Abstractions;

public record GoogleProfile(string Email, string FirstName, string LastName);

public interface IGoogleAuthService
{
    /// <summary>Datos de la cuenta, o null si el token no es válido o no fue emitido para esta aplicación.</summary>
    Task<GoogleProfile?> GetProfileAsync(string accessToken, CancellationToken cancellationToken = default);
}
