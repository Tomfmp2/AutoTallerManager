using Application.Common;
using Application.Features.Admin.Audits;
using Application.Features.Admin.Users.Commands;
using Application.Features.Admin.Users.Queries;
using Application.Features.Dashboard.Queries;
using Domain.Constants;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Api.Controllers;

[Route("api/admin")]
[Authorize(Roles = RoleNames.Admin)]
public class AdminController(ISender sender) : ApiController(sender)
{
    [HttpGet("resumen")]
    public Task<ActionResult<AdminStatsDto>> Resumen() => Send(new GetAdminStatsQuery());

    /// <summary>Historial de cambios: quién, cuándo, qué decía antes y qué dice ahora.</summary>
    [HttpGet("cambios")]
    public Task<ActionResult<PagedResult<AuditDto>>> Cambios([FromQuery] GetAuditsQuery query) => Send(query);

    [HttpGet("usuarios")]
    public Task<ActionResult<List<UserAdminDto>>> Usuarios([FromQuery] GetAllUsersQuery query) => Send(query);

    [HttpPut("usuarios/{id:int}")]
    public Task<IActionResult> UpdateUser(int id, UpdateUserCommand command)
    {
        (command.Id, command.RequestedByUserId) = (id, UserId);
        return Send(command);
    }

    /// <summary>Cierra el acceso de la cuenta sin borrar lo que hizo.</summary>
    [HttpDelete("usuarios/{id:int}")]
    public Task<IActionResult> DeactivateUser(int id) => Send(new DeactivateUserCommand(id, UserId));
}
