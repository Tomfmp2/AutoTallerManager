using Domain.Entities;

namespace Application.Abstractions;

public record AccessToken(string Value, DateTime ExpiresAt);

public interface IJwtService
{
    AccessToken GenerateToken(User user, string roleName);
    string GenerateRefreshToken();
}
