using Application.Abstractions;
using Application.Common;
using Domain.Constants;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Application.Features.Recepcion.Queries;

public record GetActiveMechanicsQuery : IRequest<Result<List<MechanicDto>>>;

public class MechanicDto
{
    public int Id { get; set; }
    public string Nombre { get; set; } = string.Empty;
    public string Correo { get; set; } = string.Empty;
    public string? Telefono { get; set; }
    public List<string> Especialidades { get; set; } = new();
    /// <summary>Vehículos que tiene entre manos ahora mismo.</summary>
    public int OrdenesActivas { get; set; }
}

public class GetActiveMechanicsQueryHandler : IRequestHandler<GetActiveMechanicsQuery, Result<List<MechanicDto>>>
{
    private readonly IApplicationDbContext _context;

    public GetActiveMechanicsQueryHandler(IApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<Result<List<MechanicDto>>> Handle(GetActiveMechanicsQuery request, CancellationToken cancellationToken)
    {
        var mechanics = await _context.Users
            .Where(u => u.UserRoles.Any(r => r.Role!.Name == RoleNames.Mechanic))
            .Include(u => u.Person).ThenInclude(p => p!.Emails).ThenInclude(e => e.EmailDomain)
            .Include(u => u.UserSpecialties).ThenInclude(s => s.MechanicSpecialty)
            .AsNoTracking()
            .ToListAsync(cancellationToken);

        var workload = await _context.ServiceOrders
            .Where(o => o.MechanicId != null && !o.OrderStatus!.IsFinal && o.OrderStatus.Name != OrderStatusNames.Completed)
            .GroupBy(o => o.MechanicId!.Value)
            .Select(g => new { MechanicId = g.Key, Count = g.Count() })
            .ToDictionaryAsync(g => g.MechanicId, g => g.Count, cancellationToken);

        return mechanics
            .Select(u => new MechanicDto
            {
                Id = u.Id,
                Nombre = u.Person.FullName(),
                Correo = u.Person.PrimaryEmail() ?? string.Empty,
                Telefono = u.Person?.Phone,
                Especialidades = u.UserSpecialties.Select(s => s.MechanicSpecialty!.Name).Order().ToList(),
                OrdenesActivas = workload.GetValueOrDefault(u.Id)
            })
            .OrderBy(m => m.Nombre)
            .ToList();
    }
}
