using System.Security.Cryptography;
using System.Text;
using Application.Abstractions;
using Application.Common;
using Application.Features.Usuarios.DTOs;
using Domain.Constants;
using Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace Application.Features.Usuarios;

internal static class UserSessions
{
    private static readonly TimeSpan RefreshTokenLifetime = TimeSpan.FromDays(7);

    public static IQueryable<User> IncludeSessionData(this IQueryable<User> users) => users
        .Include(u => u.Person).ThenInclude(p => p!.Emails).ThenInclude(e => e.EmailDomain)
        .Include(u => u.UserRoles).ThenInclude(r => r.Role)
        .Include(u => u.UserSpecialties).ThenInclude(s => s.MechanicSpecialty);

    public static Task<User?> FindByEmailAsync(
        this IQueryable<User> users, string email, CancellationToken cancellationToken)
    {
        if (!EmailAddress.TryParse(email, out var address))
            return Task.FromResult<User?>(null);
        return users.FirstOrDefaultAsync(u => u.Person!.Emails.Any(e =>
            e.EmailUser.ToLower() == address.User && e.EmailDomain!.Domain.ToLower() == address.Domain), cancellationToken);
    }

    /// <summary>Entrega un token de acceso y uno de renovación. En la base solo queda la huella del segundo.</summary>
    public static async Task<LoginResponseDto> OpenSessionAsync(
        this IApplicationDbContext db, IJwtService jwt, User user, CancellationToken cancellationToken)
    {
        var role = user.UserRoles.First().Role!.Name;
        var accessToken = jwt.GenerateToken(user, role);
        var refreshToken = jwt.GenerateRefreshToken();

        user.RefreshToken = Fingerprint(refreshToken);
        user.RefreshTokenExpiryTime = DateTime.UtcNow + RefreshTokenLifetime;
        user.LastLoginDate = DateTime.UtcNow;
        await db.SaveChangesAsync(cancellationToken);

        return new LoginResponseDto
        {
            Token = accessToken.Value,
            ExpirationTime = accessToken.ExpiresAt,
            RefreshToken = refreshToken,
            RefreshTokenExpirationTime = user.RefreshTokenExpiryTime.Value,
            UserId = user.Id,
            Nombre = user.Person.FullName(),
            Email = user.Person.PrimaryEmail() ?? string.Empty,
            Rol = role,
            EsJefeTaller = user.UserSpecialties.Any(s => s.MechanicSpecialty?.Name == SpecialtyNames.WorkshopChief)
        };
    }

    public static string Fingerprint(string token) =>
        Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(token)));
}
