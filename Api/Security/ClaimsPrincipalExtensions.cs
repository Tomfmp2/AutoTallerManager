using System.Security.Claims;

namespace Api.Security;

public static class ClaimsPrincipalExtensions
{
    public static int? FindUserId(this ClaimsPrincipal user) =>
        int.TryParse(user.FindFirstValue(ClaimTypes.NameIdentifier), out var id) ? id : null;
}
