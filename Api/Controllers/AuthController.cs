using Api.Errors;
using Api.Security;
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
[EnableRateLimiting(RateLimits.Credentials)]
public class AuthController(ISender sender) : ApiController(sender)
{
    [HttpPost("login")]
    public async Task<ActionResult<LoginResponseDto>> Login(LoginCommand command)
    {
        var result = await Sender.Send(command);
        return result.IsSuccess ? result.Value : Unauthorized(new ApiError(result.Error));
    }

    /// <summary>Cambia el token de renovación por una sesión nueva. Cada token sirve una sola vez.</summary>
    [HttpPost("refresh")]
    public async Task<ActionResult<LoginResponseDto>> Refresh(RefreshSessionCommand command)
    {
        var result = await Sender.Send(command);
        return result.IsSuccess ? result.Value : Unauthorized(new ApiError(result.Error));
    }

    [HttpPost("logout")]
    [Authorize]
    public async Task<IActionResult> Logout()
    {
        await Sender.Send(new LogoutCommand(UserId));
        return NoContent();
    }

    /// <summary>Devuelve la sesión si la cuenta existe o los datos de Google para completar el registro.</summary>
    [HttpPost("google")]
    public Task<ActionResult<GoogleLoginResult>> Google(GoogleLoginCommand command) => Send(command);

    /// <summary>Un cliente crea su propia cuenta.</summary>
    [HttpPost("register-public")]
    public Task<IActionResult> RegisterPublic(PublicRegisterCommand command) => Create(command);

    [HttpPost("register-google")]
    public Task<IActionResult> RegisterGoogle(RegisterGoogleCommand command) => Create(command);

    /// <summary>El personal crea la cuenta de otra persona. Recepción solo puede crear mecánicos y clientes.</summary>
    [HttpPost("register")]
    [Authorize(Roles = RoleNames.FrontDesk)]
    [DisableRateLimiting]
    public Task<IActionResult> Register(RegisterCommand command)
    {
        command.RequestedByAdmin = User.IsInRole(RoleNames.Admin);
        return Create(command);
    }
}
