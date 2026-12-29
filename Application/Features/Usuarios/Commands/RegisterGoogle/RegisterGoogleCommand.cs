using Application.Abstractions;
using Application.Common;
using Domain.Constants;
using MediatR;

namespace Application.Features.Usuarios.Commands.RegisterGoogle;

/// <summary>Completa el registro de una cuenta de Google. El correo sale del token, nunca de lo que envíe el navegador.</summary>
public class RegisterGoogleCommand : IRequest<Result<int>>
{
    public string AccessToken { get; set; } = null!;
    public string FirstName { get; set; } = null!;
    public string LastName { get; set; } = null!;
    public string Phone { get; set; } = null!;
    public DateTime DateOfBirth { get; set; }
}

public class RegisterGoogleCommandHandler : IRequestHandler<RegisterGoogleCommand, Result<int>>
{
    private readonly IApplicationDbContext _db;
    private readonly IGoogleAuthService _googleAuthService;
    private readonly IJwtService _jwtService;
    private readonly IPasswordHasher _passwordHasher;

    public RegisterGoogleCommandHandler(
        IApplicationDbContext db, IGoogleAuthService googleAuthService, IJwtService jwtService, IPasswordHasher passwordHasher)
    {
        _db = db;
        _googleAuthService = googleAuthService;
        _jwtService = jwtService;
        _passwordHasher = passwordHasher;
    }

    public async Task<Result<int>> Handle(RegisterGoogleCommand request, CancellationToken cancellationToken)
    {
        var profile = await _googleAuthService.GetProfileAsync(request.AccessToken, cancellationToken);
        if (profile is null)
            return Result<int>.Failure("Google no confirmó tu cuenta. Inténtalo de nuevo.");

        // Estas cuentas solo entran con Google: la contraseña es aleatoria y nadie la conoce.
        var unusablePassword = _passwordHasher.Hash(_jwtService.GenerateRefreshToken());
        return await _db.RegisterAccountAsync(new NewAccount(
            request.FirstName, request.LastName, profile.Email, request.Phone,
            unusablePassword, RoleNames.Customer, request.DateOfBirth, EmailVerified: true), cancellationToken);
    }
}
