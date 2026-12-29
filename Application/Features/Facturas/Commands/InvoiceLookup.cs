using Application.Abstractions;
using Application.Common;
using Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace Application.Features.Facturas.Commands;

internal static class InvoiceLookup
{
    /// <param name="customerUserId">
    /// Usuario del cliente que decide. Es null cuando decide recepción en su nombre (por teléfono o en el mostrador).
    /// </param>
    public static async Task<Result<Invoice>> FindInvoiceAsync(
        this IApplicationDbContext db, int invoiceId, int? customerUserId, CancellationToken cancellationToken)
    {
        var invoice = await db.Invoices
            .Include(i => i.ServiceOrder).ThenInclude(o => o!.OrderStatus)
            .Include(i => i.ServiceOrder).ThenInclude(o => o!.Vehicle)
            .FirstOrDefaultAsync(i => i.Id == invoiceId, cancellationToken);

        // La misma respuesta si no existe o es de otro cliente: no se revela cuál de las dos.
        if (invoice is null || (customerUserId is not null &&
            await db.FindOwnerUserIdAsync(invoice.ServiceOrder!.VehicleId, cancellationToken) != customerUserId))
            return Result<Invoice>.NotFound("Factura no encontrada.");
        return invoice;
    }
}
