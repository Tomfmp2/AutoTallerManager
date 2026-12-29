using Application.Features.Appointments.Commands.ScheduleAppointment;
using Application.Features.Dashboard.Commands;
using Application.Features.Dashboard.Queries;
using Application.Features.Facturas.Commands.ApproveInvoice;
using Application.Features.Facturas.Commands.RejectInvoice;
using Application.Features.Facturas.DTOs;
using Application.Features.Facturas.Queries.GetFacturasCliente;
using Application.Features.OrdenesServicio.DTOs;
using Application.Features.OrdenesServicio.Queries.GetOrderReports;
using Domain.Constants;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Api.Controllers;

/// <summary>Lo que un cliente ve y decide sobre sus propios vehículos.</summary>
[Route("api/cliente")]
[Authorize(Roles = RoleNames.Customer)]
public class ClienteController(ISender sender) : ApiController(sender)
{
    [HttpGet("perfil")]
    public Task<ActionResult<ClientProfileDto>> Perfil() => Send(new GetClientProfileQuery(UserId));

    [HttpGet("vehiculos")]
    public Task<ActionResult<List<ClientVehicleDto>>> Vehiculos() => Send(new GetClientVehiclesQuery(UserId));

    [HttpPost("vehiculos")]
    public Task<IActionResult> RegistrarVehiculo(RegisterClientVehicleCommand command)
    {
        command.UserId = UserId;
        return Create(command);
    }

    [HttpGet("ordenes")]
    public Task<ActionResult<List<OrdenServicioDto>>> Ordenes() => Send(new GetClientOrdersQuery(UserId));

    [HttpGet("ordenes/{id:int}/informes")]
    public Task<ActionResult<List<ServiceOrderReportDto>>> Informes(int id) => Send(new GetOrderReportsQuery(id, UserId));

    [HttpPost("citas")]
    public Task<IActionResult> PedirCita(ScheduleAppointmentCommand command)
    {
        command.UserId = UserId;
        return Create(command);
    }

    [HttpGet("facturas")]
    public Task<ActionResult<List<FacturaDto>>> Facturas() => Send(new GetFacturasClienteQuery(UserId));

    [HttpPost("facturas/{id:int}/aprobar")]
    public Task<IActionResult> AprobarFactura(int id) => Send(new ApproveInvoiceCommand(id, UserId));

    [HttpPost("facturas/{id:int}/rechazar")]
    public Task<IActionResult> RechazarFactura(int id, ReasonRequest request) =>
        Send(new RejectInvoiceCommand(id, UserId, request.Reason));
}
