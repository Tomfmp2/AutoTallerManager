using Application.Abstractions;
using Domain.Constants;
using Microsoft.EntityFrameworkCore;

namespace Application.Features.JefeTaller;

internal static class MechanicLookup
{
    public static Task<bool> IsActiveMechanicAsync(
        this IApplicationDbContext db, int userId, CancellationToken cancellationToken) =>
        db.Users.AnyAsync(u => u.Id == userId && u.UserRoles.Any(r => r.Role!.Name == RoleNames.Mechanic), cancellationToken);
}
