using Application.Abstractions;

namespace Api.Security;

public class CurrentUserService(IHttpContextAccessor accessor) : ICurrentUserService
{
    public int? UserId => accessor.HttpContext?.User.FindUserId();
}
