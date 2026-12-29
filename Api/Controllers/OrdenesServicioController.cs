using Application.Common;
using Application.Features.Admin.Appointments.Commands;
using Application.Features.OrdenesServicio.Commands.CreateOrdenServicio;
using Application.Features.OrdenesServicio.DTOs;
using Application.Features.OrdenesServicio.Queries.GetAllOrdenesServicio;
using Application.Features.OrdenesServicio.Queries.GetOrderReports;
using Application.Features.OrdenesServicio.Queries.GetOrdenServicioById;
using Application.Features.Recepcion.Commands.DeliverVehicle;
using Application.Features.Recepcion.Commands.GenerateInvoice;
using Application.Features.Recepcion.Commands.MarkNoShow;
using Domain.Constants;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Api.Controllers;

[Route("api/ordenes")]
[Authorize(Roles = RoleNames.Staff)]
public class OrdenesServicioController(ISender sender) : ApiController(sender)
{
    [HttpGet]
    public Task<ActionResult<PagedResult<OrdenServicioDto>>> GetAll([FromQuery] GetAllOrdenesServicioQuery query) => Send(query);

    [HttpGet("{id:int}")]
    public Task<ActionResult<OrdenServicioDto>> GetById(int id) => Send(new GetOrdenServicioByIdQuery { Id = id });

    /// <summary>Diagnósticos y avances de la orden, del más antiguo al más reciente.</summary>
    [HttpGet("{id:int}/informes")]
    public Task<ActionResult<List<ServiceOrderReportDto>>> GetReports(int id) => Send(new GetOrderReportsQuery(id, CustomerUserId: null));

    /// <summary>Recepción agenda una cita a nombre de un cliente.</summary>
    [HttpPost]
    [Authorize(Roles = RoleNames.FrontDesk)]
    public Task<IActionResult> Create(CreateOrdenServicioCommand command)
    {
        command.ReceptionistId = UserId;
        return base.Create(command);
    }

    /// <summary>Arma la factura con el diagnóstico y se la envía al cliente para que la apruebe.</summary>
    [HttpPost("{id:int}/factura")]
    [Authorize(Roles = RoleNames.FrontDesk)]
    public Task<IActionResult> GenerateInvoice(int id) => base.Create(new GenerateInvoiceCommand(id));

    [HttpPost("{id:int}/entregar")]
    [Authorize(Roles = RoleNames.FrontDesk)]
    public Task<IActionResult> Deliver(int id) => Send(new DeliverVehicleCommand(id));

    [HttpPost("{id:int}/cancelar")]
    [Authorize(Roles = RoleNames.FrontDesk)]
    public Task<IActionResult> Cancel(int id) => Send(new CancelAppointmentCommand(id));

    /// <summary>El cliente no llegó a la cita.</summary>
    [HttpPost("{id:int}/no-asistio")]
    [Authorize(Roles = RoleNames.FrontDesk)]
    public Task<IActionResult> NoShow(int id) => Send(new MarkNoShowCommand(id));
}
