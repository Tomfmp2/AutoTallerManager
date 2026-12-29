using Application.Abstractions;
using Application.Common;
using Application.Features.Usuarios.DTOs;
using Domain.Constants;
using Domain.Entities;
using MediatR;

namespace Application.Features.Usuarios.Commands.GoogleLogin;

public record GoogleLoginCommand(string AccessToken) : IRequest<Result<GoogleLoginResult>>;

/// <summary>Trae la sesión si la cuenta existe; si no, los datos de Google para completar el registro.</summary>
public record GoogleLoginResult(LoginResponseDto? Session, GoogleProfile? Profile);

public class GoogleLoginCommandHandler : IRequestHandler<GoogleLoginCommand, Result<GoogleLoginResult>>
{
    private readonly IApplicationDbContext _db;
    private readonly IJwtService _jwtService;
    private readonly IGoogleAuthService _googleAuthService;
    private readonly IPasswordHasher _passwordHasher;

    public GoogleLoginCommandHandler(
        IApplicationDbContext db, IJwtService jwtService, IGoogleAuthService googleAuthService, IPasswordHasher passwordHasher)
    {
        _passwordHasher = passwordHasher;
        _db = db;
        _jwtService = jwtService;
        _googleAuthService = googleAuthService;
    }

    public async Task<Result<GoogleLoginResult>> Handle(GoogleLoginCommand request, CancellationToken cancellationToken)
    {
        var profile = await _googleAuthService.GetProfileAsync(request.AccessToken, cancellationToken);
        if (profile is null)
            return Result<GoogleLoginResult>.Failure("Google no confirmó tu cuenta. Inténtalo de nuevo.");

        var user = await _db.Users.IncludeSessionData().FindByEmailAsync(profile.Email, cancellationToken);
        if (user is null)
            return new GoogleLoginResult(null, profile);

        ConfirmOwnership(user, profile.Email);
        return new GoogleLoginResult(await _db.OpenSessionAsync(_jwtService, user, cancellationToken), null);
    }

    /// <summary>
    /// El registro público no comprueba el correo, así que otra persona pudo crear esta cuenta con él.
    /// La primera vez que el dueño entra con Google, la contraseña que tuviera deja de servir.
    /// Las cuentas del personal las crea el taller y no corren ese riesgo.
    /// </summary>
    private void ConfirmOwnership(User user, string address)
    {
        var email = user.Person!.Emails.First(e => string.Equals($"{e.EmailUser}@{e.EmailDomain!.Domain}", address, StringComparison.OrdinalIgnoreCase));
        if (email.IsVerified)
            return;

        email.IsVerified = true;
        if (user.UserRoles.Any(r => r.Role!.Name == RoleNames.Customer))
            user.PasswordHash = _passwordHasher.Hash(_jwtService.GenerateRefreshToken());
    }
}
