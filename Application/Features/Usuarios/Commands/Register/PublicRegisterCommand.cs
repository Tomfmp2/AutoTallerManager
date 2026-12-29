using Application.Abstractions;
using Application.Common;
using Domain.Constants;
using MediatR;

namespace Application.Features.Usuarios.Commands.Register;

/// <summary>Un cliente crea su propia cuenta.</summary>
public class PublicRegisterCommand : IRequest<Result<int>>
{
    public string FirstName { get; set; } = null!;
    public string LastName { get; set; } = null!;
    public string Email { get; set; } = null!;
    public string Password { get; set; } = null!;
    public string Phone { get; set; } = null!;
    public DateTime DateOfBirth { get; set; }
}

public class PublicRegisterCommandHandler : IRequestHandler<PublicRegisterCommand, Result<int>>
{
    private readonly IApplicationDbContext _db;
    private readonly IPasswordHasher _passwordHasher;

    public PublicRegisterCommandHandler(IApplicationDbContext db, IPasswordHasher passwordHasher)
    {
        _db = db;
        _passwordHasher = passwordHasher;
    }

    public Task<Result<int>> Handle(PublicRegisterCommand request, CancellationToken cancellationToken) =>
        _db.RegisterAccountAsync(new NewAccount(
            request.FirstName, request.LastName, request.Email, request.Phone,
            _passwordHasher.Hash(request.Password), RoleNames.Customer, request.DateOfBirth), cancellationToken);
}
