namespace Application.Features.Facturas.DTOs;

/// <summary>
/// Detalle de línea en una factura. Cada línea representa mano de obra o un repuesto.
/// </summary>
public class DetalleFacturaDto
{
    public string Concepto { get; set; } = null!;
    public int Cantidad { get; set; }
    public decimal PrecioUnitario { get; set; }
    public decimal Subtotal { get; set; }
}
