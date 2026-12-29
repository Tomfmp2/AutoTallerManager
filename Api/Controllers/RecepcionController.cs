using Application.Features.Recepcion.Queries;
using Domain.Constants;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Api.Controllers;

[Route("api/recepcion")]
[Authorize(Roles = RoleNames.FrontDesk)]
public class RecepcionController(ISender sender) : ApiController(sender)
{
    [HttpGet("resumen")]
    public Task<ActionResult<ReceptionStatsDto>> Resumen() => Send(new GetReceptionStatsQuery());

    [HttpGet("mecanicos")]
    public Task<ActionResult<List<MechanicDto>>> Mecanicos() => Send(new GetActiveMechanicsQuery());
}
