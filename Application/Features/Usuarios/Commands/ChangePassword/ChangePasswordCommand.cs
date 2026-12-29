using System.Text.Json.Serialization;
using Application.Abstractions;
using Application.Common;
using Application.Features.Usuarios.Commands.Register;
using Application.Features.Usuarios.DTOs;
using FluentValidation;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Application.Features.Usuarios.Commands.ChangePassword;

/// <summary>Cambia la contraseña y abre una sesión nueva: las que hubiera en otros equipos dejan de renovarse.</summary>
public class ChangePasswordCommand : IRequest<Result<LoginResponseDto>>
{
    [JsonIgnore]
    public int UserId { get; set; }
    public string CurrentPassword { get; set; } = null!;
    public string NewPassword { get; set; } = null!;
}

public class ChangePasswordCommandValidator : AbstractValidator<ChangePasswordCommand>
{
    public ChangePasswordCommandValidator()
    {
        RuleFor(c => c.NewPassword).NewPassword();
        RuleFor(c => c.NewPassword).NotEqual(c => c.CurrentPassword).WithMessage("La contraseña nueva es igual a la actual.");
    }
}

public class ChangePasswordCommandHandler : IRequestHandler<ChangePasswordCommand, Result<LoginResponseDto>>
{
    private readonly IApplicationDbContext _db;
    private readonly IJwtService _jwtService;
    private readonly IPasswordHasher _passwordHasher;

    public ChangePasswordCommandHandler(IApplicationDbContext db, IJwtService jwtService, IPasswordHasher passwordHasher)
    {
        _db = db;
        _jwtService = jwtService;
        _passwordHasher = passwordHasher;
    }

    public async Task<Result<LoginResponseDto>> Handle(ChangePasswordCommand request, CancellationToken cancellationToken)
    {
        var user = await _db.Users.IncludeSessionData().FirstAsync(u => u.Id == request.UserId, cancellationToken);
        if (!_passwordHasher.Verify(request.CurrentPassword, user.PasswordHash))
            return Result<LoginResponseDto>.Failure("La contraseña actual no es esa.");

        user.PasswordHash = _passwordHasher.Hash(request.NewPassword);
        return await _db.OpenSessionAsync(_jwtService, user, cancellationToken);
    }
}
