using Application.Abstractions;
using Application.Common;
using Application.Features.Usuarios.DTOs;
using MediatR;

namespace Application.Features.Usuarios.Commands.Login;

public class LoginCommand : IRequest<Result<LoginResponseDto>>
{
    public string Email { get; set; } = null!;
    public string Password { get; set; } = null!;
}

public class LoginCommandHandler : IRequestHandler<LoginCommand, Result<LoginResponseDto>>
{
    private readonly IApplicationDbContext _db;
    private readonly IJwtService _jwtService;
    private readonly IPasswordHasher _passwordHasher;

    public LoginCommandHandler(IApplicationDbContext db, IJwtService jwtService, IPasswordHasher passwordHasher)
    {
        _db = db;
        _jwtService = jwtService;
        _passwordHasher = passwordHasher;
    }

    public async Task<Result<LoginResponseDto>> Handle(LoginCommand request, CancellationToken cancellationToken)
    {
        var user = await _db.Users.IncludeSessionData().FindByEmailAsync(request.Email, cancellationToken);

        // Un solo mensaje para los dos casos: así nadie averigua qué correos tienen cuenta.
        if (user is null || !_passwordHasher.Verify(request.Password, user.PasswordHash))
            return Result<LoginResponseDto>.Failure("Correo o contraseña incorrectos.");

        return await _db.OpenSessionAsync(_jwtService, user, cancellationToken);
    }
}
