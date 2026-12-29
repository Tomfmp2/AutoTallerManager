using Application.Abstractions;
using Application.Common;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Application.Features.Admin.Users.Commands;

/// <summary>
/// Cierra el acceso de una cuenta. No la borra: sus órdenes, facturas y cambios registrados
/// tienen que seguir diciendo quién los hizo.
/// </summary>
public record DeactivateUserCommand(int Id, int RequestedByUserId) : IRequest<Result>;

public class DeactivateUserCommandHandler : IRequestHandler<DeactivateUserCommand, Result>
{
    private readonly IApplicationDbContext _context;

    public DeactivateUserCommandHandler(IApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<Result> Handle(DeactivateUserCommand request, CancellationToken cancellationToken)
    {
        if (request.Id == request.RequestedByUserId)
            return Result.Failure("No puedes desactivar tu propia cuenta.");

        var user = await _context.Users.FirstOrDefaultAsync(u => u.Id == request.Id, cancellationToken);
        if (user is null)
            return Result.NotFound("Usuario no encontrado.");

        user.IsActive = false;
        user.RefreshToken = null;
        await _context.SaveChangesAsync(cancellationToken);
        return Result.Success();
    }
}
