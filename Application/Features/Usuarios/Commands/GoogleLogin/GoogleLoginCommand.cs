using Application.Abstractions;
using Application.Common;
using Application.Features.Usuarios.DTOs;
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

    public GoogleLoginCommandHandler(IApplicationDbContext db, IJwtService jwtService, IGoogleAuthService googleAuthService)
    {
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
        return user is null
            ? new GoogleLoginResult(null, profile)
            : new GoogleLoginResult(await _db.OpenSessionAsync(_jwtService, user, cancellationToken), null);
    }
}
