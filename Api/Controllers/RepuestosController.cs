using Application.Common;
using Application.Features.Repuestos.Commands.CreateRepuesto;
using Application.Features.Repuestos.Commands.DeleteRepuesto;
using Application.Features.Repuestos.Commands.UpdateRepuesto;
using Application.Features.Repuestos.DTOs;
using Application.Features.Repuestos.Queries.GetAllRepuestos;
using Application.Features.Repuestos.Queries.GetRepuestoById;
using Domain.Constants;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Api.Controllers;

[Route("api/repuestos")]
[Authorize(Roles = RoleNames.Staff)]
public class RepuestosController(ISender sender) : ApiController(sender)
{
    [HttpGet]
    public Task<ActionResult<PagedResult<RepuestoDto>>> GetAll([FromQuery] GetAllRepuestosQuery query) => Send(query);

    [HttpGet("{id:int}")]
    public Task<ActionResult<RepuestoDto>> GetById(int id) => Send(new GetRepuestoByIdQuery { Id = id });

    [HttpPost]
    [Authorize(Roles = RoleNames.FrontDesk)]
    public Task<IActionResult> Create(CreateRepuestoCommand command) => base.Create(command);

    [HttpPut("{id:int}")]
    [Authorize(Roles = RoleNames.FrontDesk)]
    public Task<IActionResult> Update(int id, UpdateRepuestoCommand command)
    {
        command.Id = id;
        return Send(command);
    }

    [HttpDelete("{id:int}")]
    [Authorize(Roles = RoleNames.Admin)]
    public Task<IActionResult> Delete(int id) => Send(new DeleteRepuestoCommand { Id = id });
}
