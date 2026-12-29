using Application.Abstractions;
using Application.Common;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Application.Features.Dashboard.Queries;

public record GetClientProfileQuery(int UserId) : IRequest<Result<ClientProfileDto>>;

public record ClientProfileDto(
    string FirstName, string LastName, string? Email, string? Phone, DateTime? DateOfBirth, DateTime MemberSince);

public class GetClientProfileQueryHandler : IRequestHandler<GetClientProfileQuery, Result<ClientProfileDto>>
{
    private readonly IApplicationDbContext _db;

    public GetClientProfileQueryHandler(IApplicationDbContext db)
    {
        _db = db;
    }

    public async Task<Result<ClientProfileDto>> Handle(GetClientProfileQuery request, CancellationToken cancellationToken)
    {
        var user = await _db.Users
            .Include(u => u.Person).ThenInclude(p => p!.Emails).ThenInclude(e => e.EmailDomain)
            .AsNoTracking()
            .FirstOrDefaultAsync(u => u.Id == request.UserId, cancellationToken);
        if (user?.Person is not { } person)
            return Result<ClientProfileDto>.NotFound("Perfil no encontrado.");

        return new ClientProfileDto(
            person.FirstName, person.LastName, person.PrimaryEmail(), person.Phone, person.DateOfBirth, user.CreatedAt);
    }
}
