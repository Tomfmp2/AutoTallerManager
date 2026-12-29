using Application.Abstractions;
using Application.Common;
using Application.Features.Usuarios.DTOs;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Application.Features.Usuarios.Commands.RefreshSession;

/// <summary>Cambia el token de renovación por una sesión nueva. Cada token sirve una sola vez.</summary>
public record RefreshSessionCommand(string RefreshToken) : IRequest<Result<LoginResponseDto>>;

public class RefreshSessionCommandHandler : IRequestHandler<RefreshSessionCommand, Result<LoginResponseDto>>
{
    private readonly IApplicationDbContext _db;
    private readonly IJwtService _jwtService;

    public RefreshSessionCommandHandler(IApplicationDbContext db, IJwtService jwtService)
    {
        _db = db;
        _jwtService = jwtService;
    }

    public async Task<Result<LoginResponseDto>> Handle(RefreshSessionCommand request, CancellationToken cancellationToken)
    {
        var fingerprint = UserSessions.Fingerprint(request.RefreshToken ?? string.Empty);
        var user = await _db.Users.IncludeSessionData()
            .FirstOrDefaultAsync(u => u.RefreshToken == fingerprint && u.RefreshTokenExpiryTime > DateTime.UtcNow, cancellationToken);
        if (user is null)
            return Result<LoginResponseDto>.Failure("La sesión venció. Entra de nuevo.");

        return await _db.OpenSessionAsync(_jwtService, user, cancellationToken);
    }
}
