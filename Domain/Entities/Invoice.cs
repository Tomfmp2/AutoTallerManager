using Domain.Common;
using Domain.Constants;

namespace Domain.Entities;

public class Invoice : BaseEntity
{
    public const decimal VatRate = 0.19m;

    public int ServiceOrderId { get; set; }
    public int? PaymentMethodId { get; set; }
    public string InvoiceNumber { get; set; } = string.Empty;
    public DateTime InvoiceDate { get; set; } = DateTime.UtcNow;
    public string PaymentStatus { get; set; } = InvoiceStatusNames.AwaitingApproval;
    public decimal LaborCost { get; set; } = 0;
    public decimal Subtotal { get; set; }
    public decimal Taxes { get; set; } = 0;
    public decimal Total { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime? LastModifiedAt { get; set; }
    // Navegacion
    public ServiceOrder? ServiceOrder { get; set; }
    public PaymentMethod? PaymentMethod { get; set; }
    public ICollection<InvoiceDetail> Details { get; set; } = new List<InvoiceDetail>();

    /// <summary>
    /// Calcula la factura (mano de obra, repuestos e IVA) y la deja a la espera del cliente.
    /// Si ya había una rechazada, la reemplaza. La orden debe traer su servicio y sus repuestos.
    /// </summary>
    public void Quote(ServiceOrder order, int hours)
    {
        Details.Clear();
        AddDetail($"Mano de obra: {order.ServiceType!.Name}", hours, order.ServiceType.PricePerHour);
        LaborCost = Details.Sum(d => d.Subtotal);

        foreach (var line in order.ServiceOrderParts)
            AddDetail(line.Part?.Description ?? $"Repuesto #{line.PartId}", line.Quantity, line.AppliedUnitPrice);

        Subtotal = Details.Sum(d => d.Subtotal);
        Taxes = Math.Round(Subtotal * VatRate, 2);
        Total = Subtotal + Taxes;
        InvoiceDate = DateTime.UtcNow;
        PaymentStatus = InvoiceStatusNames.AwaitingApproval;
    }

    private void AddDetail(string concept, int quantity, decimal unitPrice) => Details.Add(new InvoiceDetail
    {
        Concept = concept,
        Quantity = quantity,
        UnitPrice = unitPrice,
        Subtotal = quantity * unitPrice
    });
}
