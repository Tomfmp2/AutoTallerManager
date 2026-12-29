using Domain.Constants;
using Domain.Entities;

namespace AutoTaller.Tests.Unit;

public class InvoiceTests
{
    [Fact]
    public void Suma_mano_de_obra_repuestos_e_IVA()
    {
        var invoice = new Invoice();

        invoice.Quote(BrakeOrder(pads: 1), hours: 3);

        Assert.Equal(156_000m, invoice.LaborCost); // 3 h a $52.000
        Assert.Equal(316_000m, invoice.Subtotal); // más las pastillas de $160.000
        Assert.Equal(60_040m, invoice.Taxes); // 19 %
        Assert.Equal(376_040m, invoice.Total);
        Assert.Equal(InvoiceStatusNames.AwaitingApproval, invoice.PaymentStatus);
    }

    [Fact]
    public void Volver_a_cotizar_reemplaza_lo_anterior()
    {
        var invoice = new Invoice();
        invoice.Quote(BrakeOrder(pads: 2), hours: 3);
        invoice.PaymentStatus = InvoiceStatusNames.Rejected;

        invoice.Quote(BrakeOrder(pads: 0), hours: 1);

        Assert.Equal("Mano de obra: Cambio de Frenos", Assert.Single(invoice.Details).Concept);
        Assert.Equal(61_880m, invoice.Total);
        Assert.Equal(InvoiceStatusNames.AwaitingApproval, invoice.PaymentStatus);
    }

    private static ServiceOrder BrakeOrder(int pads)
    {
        var order = new ServiceOrder { ServiceType = new ServiceType { Name = "Cambio de Frenos", PricePerHour = 52_000 } };
        if (pads > 0)
            order.ServiceOrderParts.Add(new ServiceOrderPart
            {
                Part = new Part { Description = "Pastillas de freno" },
                Quantity = pads,
                AppliedUnitPrice = 160_000
            });
        return order;
    }
}
