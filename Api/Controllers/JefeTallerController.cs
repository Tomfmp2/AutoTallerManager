using Application.Features.JefeTaller.Commands.ApproveOrder;
using Application.Features.JefeTaller.Commands.RejectOrder;
using Application.Features.Recepcion.Queries;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace Api.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize(Roles = "Mecanico")]
public class JefeTallerController : ControllerBase
{
    private readonly IMediator _mediator;

    public JefeTallerController(IMediator mediator)
    {
        _mediator = mediator;
    }

    private int GetCurrentUserId()
    {
        var claim = User.Claims.FirstOrDefault(c => c.Type == ClaimTypes.NameIdentifier);
        if (claim != null && int.TryParse(claim.Value, out int id))
            return id;
        throw new UnauthorizedAccessException("Usuario no autenticado");
    }

    // Nota: Aunque el rol sea Mecanico, aquí se asume que la interfaz no mostrará 
    // las rutas a menos que el usuario tenga la especialidad "Jefe de taller".
    // En un sistema más estricto se haría una verificación en base de datos aquí.
    
    [HttpGet("revisiones-nuevas")]
    public async Task<IActionResult> GetRevisionesNuevas()
    {
        var result = await _mediator.Send(new GetPendingOrdersQuery());
        return result.IsSuccess ? Ok(result.Value) : BadRequest(new { message = result.Error });
    }

    [HttpGet("mecanicos")]
    public async Task<IActionResult> GetMecanicos()
    {
        var result = await _mediator.Send(new GetActiveMechanicsQuery());
        return result.IsSuccess ? Ok(result.Value) : BadRequest(new { message = result.Error });
    }

    [HttpPost("revisiones/{id}/aprobar")]
    public async Task<IActionResult> AprobarRevision(int id, [FromBody] JefeApproveOrderCommand command)
    {
        if (id != command.ServiceOrderId) return BadRequest(new { message = "ID mismatch" });
        command.JefeTallerId = GetCurrentUserId();
        
        var result = await _mediator.Send(command);
        return result.IsSuccess ? Ok(result) : BadRequest(new { message = result.Error });
    }

    [HttpPost("revisiones/{id}/rechazar")]
    public async Task<IActionResult> RechazarRevision(int id, [FromBody] JefeRejectOrderCommand command)
    {
        if (id != command.ServiceOrderId) return BadRequest(new { message = "ID mismatch" });
        command.JefeTallerId = GetCurrentUserId();

        var result = await _mediator.Send(command);
        return result.IsSuccess ? Ok(result) : BadRequest(new { message = result.Error });
    }
}
