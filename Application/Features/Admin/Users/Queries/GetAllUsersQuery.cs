using Application.Abstractions;
using Application.Common;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Application.Features.Admin.Users.Queries;

public class UserAdminDto
{
    public int Id { get; set; }
    public string Email { get; set; } = string.Empty;
    public string Role { get; set; } = string.Empty;
    public string FirstName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;
    public string? Phone { get; set; }
    public bool IsActive { get; set; }
    public DateTime? LastLoginDate { get; set; }
    public List<int> SpecialtyIds { get; set; } = new();
}

/// <summary>Todas las cuentas, también las desactivadas.</summary>
public class GetAllUsersQuery : IRequest<Result<List<UserAdminDto>>>
{
    public string? SearchTerm { get; set; }
}

public class GetAllUsersQueryHandler : IRequestHandler<GetAllUsersQuery, Result<List<UserAdminDto>>>
{
    private readonly IApplicationDbContext _context;

    public GetAllUsersQueryHandler(IApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<Result<List<UserAdminDto>>> Handle(GetAllUsersQuery request, CancellationToken cancellationToken)
    {
        var query = _context.Users
            .IgnoreQueryFilters()
            .Include(u => u.Person).ThenInclude(p => p!.Emails).ThenInclude(e => e.EmailDomain)
            .Include(u => u.UserRoles).ThenInclude(r => r.Role)
            .Include(u => u.UserSpecialties)
            .AsNoTracking();

        if (!string.IsNullOrWhiteSpace(request.SearchTerm))
        {
            var term = request.SearchTerm.Trim().ToLower();
            query = query.Where(u =>
                (u.Person!.FirstName + " " + u.Person.LastName).ToLower().Contains(term) ||
                u.Person.Emails.Any(e => (e.EmailUser + "@" + e.EmailDomain!.Domain).ToLower().Contains(term)));
        }

        var users = await query.OrderBy(u => u.Id).ToListAsync(cancellationToken);
        return users.Select(u => new UserAdminDto
        {
            Id = u.Id,
            Email = u.Person.PrimaryEmail() ?? string.Empty,
            Role = u.UserRoles.FirstOrDefault()?.Role?.Name ?? string.Empty,
            FirstName = u.Person!.FirstName,
            LastName = u.Person.LastName,
            Phone = u.Person.Phone,
            IsActive = u.IsActive,
            LastLoginDate = u.LastLoginDate,
            SpecialtyIds = u.UserSpecialties.Select(s => s.MechanicSpecialtyId).ToList()
        }).ToList();
    }
}
