using Application.Common;
using Domain.Entities;

namespace Application.Features.Facturas.DTOs;

public class FacturaDto
{
    public int Id { get; set; }
    public string NumeroFactura { get; set; } = null!;
    public int OrdenServicioId { get; set; }
    public string NumeroOrden { get; set; } = null!;
    public string ClienteNombre { get; set; } = null!;
    /// <summary>Es null si el vehículo se registró sin placa.</summary>
    public string? VehiclePlaca { get; set; }
    public string VehiculoNombre { get; set; } = null!;
    public DateTime FechaFactura { get; set; }
    public string EstadoPago { get; set; } = null!;
    public string? MetodoPago { get; set; }
    public decimal ManoDeObra { get; set; }
    public decimal MontoRepuestos { get; set; }
    public decimal Subtotal { get; set; }
    public decimal Iva { get; set; }
    public decimal Total { get; set; }
    public List<DetalleFacturaDto> Detalles { get; set; } = new();

    public static FacturaDto From(Invoice invoice)
    {
        var vehicle = invoice.ServiceOrder!.Vehicle!;
        return new FacturaDto
        {
            Id = invoice.Id,
            NumeroFactura = invoice.InvoiceNumber,
            OrdenServicioId = invoice.ServiceOrderId,
            NumeroOrden = invoice.ServiceOrder.Number(),
            ClienteNombre = vehicle.CurrentOwner()?.Person.FullName() ?? string.Empty,
            VehiclePlaca = vehicle.LicensePlate,
            VehiculoNombre = vehicle.ModelName(),
            FechaFactura = invoice.InvoiceDate,
            EstadoPago = invoice.PaymentStatus,
            MetodoPago = invoice.PaymentMethod?.Name,
            ManoDeObra = invoice.LaborCost,
            MontoRepuestos = invoice.Subtotal - invoice.LaborCost,
            Subtotal = invoice.Subtotal,
            Iva = invoice.Taxes,
            Total = invoice.Total,
            Detalles = invoice.Details.OrderBy(d => d.Id).Select(d => new DetalleFacturaDto
            {
                Concepto = d.Concept,
                Cantidad = d.Quantity,
                PrecioUnitario = d.UnitPrice,
                Subtotal = d.Subtotal
            }).ToList()
        };
    }
}
