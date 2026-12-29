using Application.Common;
using Application.Features.Vehiculos.Commands.CreateVehiculo;
using Application.Features.Vehiculos.Commands.DeleteVehiculo;
using Application.Features.Vehiculos.Commands.UpdateVehiculo;
using Application.Features.Vehiculos.DTOs;
using Application.Features.Vehiculos.Queries.GetAllVehiculos;
using Application.Features.Vehiculos.Queries.GetVehiculoById;
using Domain.Constants;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Api.Controllers;

[Route("api/vehiculos")]
[Authorize(Roles = RoleNames.FrontDesk)]
public class VehiculosController(ISender sender) : ApiController(sender)
{
    [HttpGet]
    public Task<ActionResult<PagedResult<VehiculoDto>>> GetAll([FromQuery] GetAllVehiculosQuery query) => Send(query);

    [HttpGet("{id:int}")]
    public Task<ActionResult<VehiculoDto>> GetById(int id) => Send(new GetVehiculoByIdQuery { Id = id });

    [HttpPost]
    public Task<IActionResult> Create(CreateVehiculoCommand command) => base.Create(command);

    [HttpPut("{id:int}")]
    public Task<IActionResult> Update(int id, UpdateVehiculoCommand command)
    {
        command.Id = id;
        return Send(command);
    }

    [HttpDelete("{id:int}")]
    public Task<IActionResult> Delete(int id) => Send(new DeleteVehiculoCommand { Id = id });
}
