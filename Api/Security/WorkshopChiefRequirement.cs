using Application.Abstractions;
using Domain.Constants;
using Microsoft.AspNetCore.Authorization;
using Microsoft.EntityFrameworkCore;

namespace Api.Security;

public static class Policies
{
    public const string WorkshopChief = nameof(WorkshopChief);
}

public class WorkshopChiefRequirement : IAuthorizationRequirement;

/// <summary>
/// El jefe de taller es un mecánico con esa especialidad. Se mira en la base y no en el token
/// para que quitarle el cargo surta efecto enseguida.
/// </summary>
public class WorkshopChiefHandler(IApplicationDbContext db) : AuthorizationHandler<WorkshopChiefRequirement>
{
    protected override async Task HandleRequirementAsync(
        AuthorizationHandlerContext context, WorkshopChiefRequirement requirement)
    {
        if (context.User.FindUserId() is not { } userId)
            return;
        var isChief = await db.Users.AnyAsync(u =>
            u.Id == userId && u.UserSpecialties.Any(s => s.MechanicSpecialty!.Name == SpecialtyNames.WorkshopChief));
        if (isChief)
            context.Succeed(requirement);
    }
}
