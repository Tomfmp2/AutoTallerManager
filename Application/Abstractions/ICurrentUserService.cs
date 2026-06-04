namespace Application.Abstractions;

public interface ICurrentUserService
{
    int? UserId { get; }
}
