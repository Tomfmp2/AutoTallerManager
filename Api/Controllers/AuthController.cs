using Api.Errors;
using Api.Security;
using Application.Common;
using Application.Features.Usuarios.Commands.ChangePassword;
using Application.Features.Usuarios.Commands.GoogleLogin;
using Application.Features.Usuarios.Commands.Login;
using Application.Features.Usuarios.Commands.Logout;
using Application.Features.Usuarios.Commands.RefreshSession;
using Application.Features.Usuarios.Commands.Register;
using Application.Features.Usuarios.Commands.RegisterGoogle;
using Application.Features.Usuarios.DTOs;
using Domain.Constants;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;

namespace Api.Controllers;

[Route("api/auth")]
public class AuthController(ISender sender) : ApiController(sender)
{
    [HttpPost("login")]
    [EnableRateLimiting(RateLimits.Credentials)]
    public async Task<ActionResult<LoginResponseDto>> Login(LoginCommand command) => Open(await Sender.Send(command));

    /// <summary>Cambia el token de la cookie por una sesión nueva. Cada token sirve una sola vez.</summary>
    [HttpPost("refresh")]
    public async Task<ActionResult<LoginResponseDto>> Refresh() =>
        Open(await Sender.Send(new RefreshSessionCommand(RefreshTokenCookie.Read(Request) ?? string.Empty)));

    [HttpPost("logout")]
    [Authorize]
    public async Task<IActionResult> Logout()
    {
        await Sender.Send(new LogoutCommand(UserId));
        RefreshTokenCookie.Delete(HttpContext);
        return NoContent();
    }

    /// <summary>Identificador público con el que la web pide la cuenta de Google. Es null si no está configurado.</summary>
    [HttpGet("google")]
    public GoogleClient GoogleClient([FromServices] IConfiguration configuration) => new(configuration["Google:ClientId"]);

    /// <summary>Devuelve la sesión si la cuenta existe o los datos de Google para completar el registro.</summary>
    [HttpPost("google")]
    [EnableRateLimiting(RateLimits.Credentials)]
    public async Task<ActionResult<GoogleLoginResult>> Google(GoogleLoginCommand command)
    {
        var result = await Sender.Send(command);
        if (result.IsFailure)
            return Failure(result);
        if (result.Value.Session is { } session)
            RefreshTokenCookie.Write(HttpContext, session.RefreshToken, session.RefreshTokenExpirationTime);
        return result.Value;
    }

    [HttpPost("password")]
    [EnableRateLimiting(RateLimits.Credentials)]
    [Authorize]
    public async Task<ActionResult<LoginResponseDto>> ChangePassword(ChangePasswordCommand command)
    {
        command.UserId = UserId;
        var result = await Sender.Send(command);
        return result.IsFailure ? Failure(result) : Open(result);
    }

    /// <summary>Un cliente crea su propia cuenta.</summary>
    [HttpPost("register-public")]
    [EnableRateLimiting(RateLimits.Credentials)]
    public Task<IActionResult> RegisterPublic(PublicRegisterCommand command) => Create(command);

    [HttpPost("register-google")]
    [EnableRateLimiting(RateLimits.Credentials)]
    public Task<IActionResult> RegisterGoogle(RegisterGoogleCommand command) => Create(command);

    /// <summary>El personal crea la cuenta de otra persona. Recepción solo puede crear mecánicos y clientes.</summary>
    [HttpPost("register")]
    [Authorize(Roles = RoleNames.FrontDesk)]
    public Task<IActionResult> Register(RegisterCommand command)
    {
        command.RequestedByAdmin = User.IsInRole(RoleNames.Admin);
        return Create(command);
    }

    private ActionResult<LoginResponseDto> Open(Result<LoginResponseDto> result)
    {
        if (result.IsFailure)
            return Unauthorized(new ApiError(result.Error));
        RefreshTokenCookie.Write(HttpContext, result.Value.RefreshToken, result.Value.RefreshTokenExpirationTime);
        return result.Value;
    }
}

public record GoogleClient(string? ClientId);
