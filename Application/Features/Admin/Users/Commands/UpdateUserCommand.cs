using Application.Abstractions;
using Application.Common;
using Application.Features.Usuarios;
using Domain.Constants;
using Domain.Entities;
using MediatR;
using Microsoft.EntityFrameworkCore;
using System.Text.Json.Serialization;

namespace Application.Features.Admin.Users.Commands;

public class UpdateUserCommand : IRequest<Result>
{
    [JsonIgnore]
    public int Id { get; set; }
    [JsonIgnore]
    public int RequestedByUserId { get; set; }
    public string FirstName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;
    public string Role { get; set; } = string.Empty;
    public bool IsActive { get; set; }
    public string? Phone { get; set; }
    public List<int>? SpecialtyIds { get; set; }
}

public class UpdateUserCommandHandler : IRequestHandler<UpdateUserCommand, Result>
{
    private readonly IApplicationDbContext _context;

    public UpdateUserCommandHandler(IApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<Result> Handle(UpdateUserCommand request, CancellationToken cancellationToken)
    {
        // Sin filtros, para poder reactivar una cuenta desactivada.
        var user = await _context.Users
            .IgnoreQueryFilters()
            .Include(u => u.Person).ThenInclude(p => p!.Emails)
            .Include(u => u.UserRoles).ThenInclude(r => r.Role)
            .Include(u => u.UserSpecialties)
            .FirstOrDefaultAsync(u => u.Id == request.Id, cancellationToken);
        if (user is null)
            return Result.NotFound("Usuario no encontrado.");

        var role = await _context.Roles.FirstOrDefaultAsync(r => r.Name == request.Role, cancellationToken);
        if (role is null)
            return Result.Failure("El rol no existe.");

        var changesRole = user.UserRoles.All(r => r.RoleId != role.Id);
        if (request.Id == request.RequestedByUserId && (changesRole || !request.IsActive))
            return Result.Failure("No puedes quitarte tu propio acceso.");

        // Quien abrió la cuenta con un correo ajeno conservaría su contraseña al recibir más permisos.
        var specialties = role.Name == RoleNames.Mechanic ? request.SpecialtyIds ?? [] : [];
        var added = specialties.Except(user.UserSpecialties.Select(s => s.MechanicSpecialtyId)).ToList();
        var becomesChief = await _context.MechanicSpecialties.AnyAsync(
            s => added.Contains(s.Id) && s.Name == SpecialtyNames.WorkshopChief, cancellationToken);
        var gainsAccess = becomesChief || (changesRole && role.Name != RoleNames.Customer);
        if (gainsAccess && user.Person!.Emails.All(e => !e.IsVerified))
            return Result.Failure("El correo de esa cuenta no está confirmado. Crea una cuenta nueva para ese cargo.");

        var phone = string.IsNullOrWhiteSpace(request.Phone) ? null : request.Phone.Trim();
        if (phone is not null && await _context.IsPhoneTakenAsync(phone, user.PersonId, cancellationToken))
            return Result.Failure("Ese teléfono ya está registrado.");

        user.Person!.FirstName = request.FirstName.Trim();
        user.Person.LastName = request.LastName.Trim();
        user.Person.Phone = phone;
        user.IsActive = request.IsActive;

        if (changesRole)
        {
            user.UserRoles.Clear();
            user.UserRoles.Add(new UserRole { RoleId = role.Id });
        }

        foreach (var removed in user.UserSpecialties.Where(s => !specialties.Contains(s.MechanicSpecialtyId)).ToList())
            user.UserSpecialties.Remove(removed);
        foreach (var specialtyId in added)
            user.UserSpecialties.Add(new UserSpecialty { MechanicSpecialtyId = specialtyId });

        await _context.SaveChangesAsync(cancellationToken);
        return Result.Success();
    }
}
