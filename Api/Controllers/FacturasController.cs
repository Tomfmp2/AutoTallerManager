using Application.Features.Facturas.Commands.ApproveInvoice;
using Application.Features.Facturas.Commands.RejectInvoice;
using Application.Features.Facturas.DTOs;
using Application.Features.Facturas.Queries.GetFacturaByOrdenId;
using Application.Features.Recepcion.Commands.ConfirmPayment;
using Domain.Constants;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Api.Controllers;

[Route("api/facturas")]
[Authorize(Roles = RoleNames.FrontDesk)]
public class FacturasController(ISender sender) : ApiController(sender)
{
    [HttpGet("orden/{ordenId:int}")]
    public Task<ActionResult<FacturaDto>> GetByOrden(int ordenId) => Send(new GetFacturaByOrdenIdQuery(ordenId));

    /// <summary>Registra la aprobación que el cliente dio en el mostrador o por teléfono.</summary>
    [HttpPost("{id:int}/aprobar")]
    public Task<IActionResult> Approve(int id) => Send(new ApproveInvoiceCommand(id, CustomerUserId: null));

    [HttpPost("{id:int}/rechazar")]
    public Task<IActionResult> Reject(int id, ReasonRequest request) =>
        Send(new RejectInvoiceCommand(id, CustomerUserId: null, request.Reason));

    [HttpPost("{id:int}/pagar")]
    public Task<IActionResult> ConfirmPayment(int id, PaymentRequest request) =>
        Send(new ConfirmPaymentCommand(id, request.PaymentMethodId));
}

public record ReasonRequest(string Reason);

public record PaymentRequest(int PaymentMethodId);
