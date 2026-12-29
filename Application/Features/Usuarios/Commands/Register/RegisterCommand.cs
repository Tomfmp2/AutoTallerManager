using Application.Abstractions;
using Application.Common;
using Domain.Constants;
using MediatR;
using Microsoft.EntityFrameworkCore;
using System.Text.Json.Serialization;

namespace Application.Features.Usuarios.Commands.Register;

/// <summary>El personal crea la cuenta de otra persona.</summary>
public class RegisterCommand : IRequest<Result<int>>
{
    [JsonIgnore]
    public bool RequestedByAdmin { get; set; }
    public string RoleName { get; set; } = null!;
    public string FirstName { get; set; } = null!;
    public string LastName { get; set; } = null!;
    public string Email { get; set; } = null!;
    public string Password { get; set; } = null!;
    public string? Phone { get; set; }
    public List<int>? SpecialtyIds { get; set; }
}

public class RegisterCommandHandler : IRequestHandler<RegisterCommand, Result<int>>
{
    // Recepción no puede crear administradores ni otras cuentas con más permisos que la suya.
    private static readonly string[] RolesForReception = [RoleNames.Mechanic, RoleNames.Customer];

    private readonly IApplicationDbContext _db;
    private readonly IPasswordHasher _passwordHasher;

    public RegisterCommandHandler(IApplicationDbContext db, IPasswordHasher passwordHasher)
    {
        _db = db;
        _passwordHasher = passwordHasher;
    }

    public async Task<Result<int>> Handle(RegisterCommand request, CancellationToken cancellationToken)
    {
        if (!request.RequestedByAdmin && !RolesForReception.Contains(request.RoleName))
            return Result<int>.Failure("Solo un administrador puede crear cuentas con ese rol.");
        if (!request.RequestedByAdmin && await GrantsWorkshopChiefAsync(request.SpecialtyIds, cancellationToken))
            return Result<int>.Failure("Solo un administrador puede nombrar al jefe de taller.");

        return await _db.RegisterAccountAsync(new NewAccount(
            request.FirstName, request.LastName, request.Email, request.Phone,
            _passwordHasher.Hash(request.Password), request.RoleName,
            SpecialtyIds: request.SpecialtyIds, EmailVerified: request.RequestedByAdmin), cancellationToken);
    }

    // La especialidad de jefe da permisos: aprueba diagnósticos y rechaza órdenes.
    private Task<bool> GrantsWorkshopChiefAsync(List<int>? specialtyIds, CancellationToken cancellationToken) =>
        _db.MechanicSpecialties.AnyAsync(
            s => (specialtyIds ?? new List<int>()).Contains(s.Id) && s.Name == SpecialtyNames.WorkshopChief, cancellationToken);
}
