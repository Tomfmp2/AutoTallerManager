using Api.Security;
using Application.Features.JefeTaller.Commands.ApproveOrder;
using Application.Features.JefeTaller.Commands.AssignMechanic;
using Application.Features.JefeTaller.Commands.RejectOrder;
using Application.Features.Recepcion.Queries;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Api.Controllers;

[Route("api/jefe-taller")]
[Authorize(Policy = Policies.WorkshopChief)]
public class JefeTallerController(ISender sender) : ApiController(sender)
{
    [HttpGet("mecanicos")]
    public Task<ActionResult<List<MechanicDto>>> Mecanicos() => Send(new GetActiveMechanicsQuery());

    /// <summary>Confirma la cita y le entrega el vehículo a un mecánico para que lo diagnostique.</summary>
    [HttpPost("ordenes/{id:int}/asignar")]
    public Task<IActionResult> Assign(int id, AssignMechanicCommand command)
    {
        command.ServiceOrderId = id;
        return Send(command);
    }

    /// <summary>Deja listo el diagnóstico: horas, repuestos y mecánico que hará el trabajo.</summary>
    [HttpPost("ordenes/{id:int}/diagnostico")]
    public Task<IActionResult> Diagnose(int id, JefeApproveOrderCommand command)
    {
        command.ServiceOrderId = id;
        command.JefeTallerId = UserId;
        return Send(command);
    }

    [HttpPost("ordenes/{id:int}/rechazar")]
    public Task<IActionResult> Reject(int id, JefeRejectOrderCommand command)
    {
        command.ServiceOrderId = id;
        return Send(command);
    }
}
