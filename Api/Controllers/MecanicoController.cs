using Application.Common;
using Application.Features.MechanicActions.Commands.CompleteMaintenance;
using Application.Features.MechanicActions.Commands.RequestExtension;
using Application.Features.MechanicActions.Commands.StartMaintenance;
using Application.Features.MechanicActions.Commands.SubmitInspectionReport;
using Application.Features.MechanicActions.Commands.SubmitProgressReport;
using Application.Features.OrdenesServicio.DTOs;
using Application.Features.OrdenesServicio.Queries.GetAllOrdenesServicio;
using Domain.Constants;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Api.Controllers;

/// <summary>Lo que hace cada mecánico con las órdenes que tiene asignadas.</summary>
[Route("api/mecanico/ordenes")]
[Authorize(Roles = RoleNames.Mechanic)]
public class MecanicoController(ISender sender) : ApiController(sender)
{
    [HttpGet]
    public Task<ActionResult<PagedResult<OrdenServicioDto>>> GetAssigned([FromQuery] GetAllOrdenesServicioQuery query)
    {
        query.MecanicoId = UserId;
        return Send(query);
    }

    [HttpPost("{id:int}/diagnostico")]
    public Task<IActionResult> SubmitInspection(int id, SubmitInspectionReportCommand command)
    {
        (command.ServiceOrderId, command.MechanicId) = (id, UserId);
        return Create(command);
    }

    [HttpPost("{id:int}/iniciar")]
    public Task<IActionResult> Start(int id) => Send(new StartMaintenanceCommand(id, UserId));

    [HttpPost("{id:int}/avance")]
    public Task<IActionResult> SubmitProgress(int id, SubmitProgressReportCommand command)
    {
        (command.ServiceOrderId, command.MechanicId) = (id, UserId);
        return Create(command);
    }

    [HttpPost("{id:int}/mas-tiempo")]
    public Task<IActionResult> RequestExtension(int id, RequestExtensionCommand command)
    {
        (command.ServiceOrderId, command.MechanicId) = (id, UserId);
        return Send(command);
    }

    [HttpPost("{id:int}/terminar")]
    public Task<IActionResult> Complete(int id, CompleteMaintenanceCommand command)
    {
        (command.ServiceOrderId, command.MechanicId) = (id, UserId);
        return Send(command);
    }
}
