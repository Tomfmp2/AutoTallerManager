using Application.Common;
using Application.Features.Clientes.Commands.CreateCliente;
using Application.Features.Clientes.Commands.DeleteCliente;
using Application.Features.Clientes.Commands.UpdateCliente;
using Application.Features.Clientes.DTOs;
using Application.Features.Clientes.Queries.GetAllClientes;
using Application.Features.Clientes.Queries.GetClienteById;
using Domain.Constants;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Api.Controllers;

[Route("api/clientes")]
[Authorize(Roles = RoleNames.FrontDesk)]
public class ClientesController(ISender sender) : ApiController(sender)
{
    [HttpGet]
    public Task<ActionResult<PagedResult<ClienteDto>>> GetAll([FromQuery] GetAllClientesQuery query) => Send(query);

    [HttpGet("{id:int}")]
    public Task<ActionResult<ClienteDto>> GetById(int id) => Send(new GetClienteByIdQuery { Id = id });

    [HttpPost]
    public Task<IActionResult> Create(CreateClienteCommand command) => base.Create(command);

    [HttpPut("{id:int}")]
    public Task<IActionResult> Update(int id, UpdateClienteCommand command)
    {
        command.Id = id;
        return Send(command);
    }

    [HttpDelete("{id:int}")]
    public Task<IActionResult> Delete(int id) => Send(new DeleteClienteCommand { Id = id });
}
