using System.Security.Claims;
using Application.Abstractions;

namespace Api.Services;

public class CurrentUserService : ICurrentUserService
{
    private readonly IHttpContextAccessor _httpContextAccessor;

    public CurrentUserService(IHttpContextAccessor httpContextAccessor)
    {
        _httpContextAccessor = httpContextAccessor;
    }

    public int? UserId
    {
        get
        {
            var userIdString = _httpContextAccessor.HttpContext?.User?.FindFirstValue(ClaimTypes.NameIdentifier)
                               ?? _httpContextAccessor.HttpContext?.User?.FindFirstValue("id")
                               ?? _httpContextAccessor.HttpContext?.User?.FindFirstValue("sub");

            if (int.TryParse(userIdString, out int userId))
            {
                return userId;
            }

            return null;
        }
    }
}
