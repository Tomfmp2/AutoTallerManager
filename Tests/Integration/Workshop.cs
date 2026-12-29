using Domain.Constants;

namespace AutoTaller.Tests.Integration;

/// <summary>El personal del taller y los pasos de una orden, para no repetirlos en cada prueba.</summary>
public class Workshop
{
    public required WorkshopApi Api { get; init; }
    public required Member Chief { get; init; }
    public required Member Mechanic { get; init; }
    public required Member Reception { get; init; }

    public static async Task<Workshop> OpenAsync(WorkshopApi api) => new()
    {
        Api = api,
        Chief = await api.NewMemberAsync(RoleNames.Mechanic, SpecialtyNames.WorkshopChief),
        Mechanic = await api.NewMemberAsync(RoleNames.Mechanic),
        Reception = await api.NewMemberAsync(RoleNames.Receptionist)
    };

    public Task<Order> GetAsync(int orderId) => Reception.Client.GetAsync<Order>($"/api/ordenes/{orderId}");

    public async Task<int> NewPartAsync(decimal price, int stock)
    {
        var categories = await Reception.Client.GetAsync<List<Option>>("/api/catalogos/categorias-repuesto");
        var part = await Reception.Client.PostAsync<Created>("/api/repuestos", new
        {
            partCategoryId = categories[0].Id,
            codigo = $"T-{Guid.NewGuid():N}"[..12],
            descripcion = "Pastillas de prueba",
            precioUnitario = price,
            stockInicial = stock,
            stockMinimo = 1
        });
        return part.Id;
    }

    public async Task<int> StockAsync(int partId) =>
        await Api.QueryAsync(async db => (await db.Parts.FindAsync(partId))!.Stock);

    public Task AssignAsync(int orderId) =>
        Chief.Client.DoAsync($"/api/jefe-taller/ordenes/{orderId}/asignar", new { mechanicId = Mechanic.Id });

    public Task InspectAsync(int orderId, int hours = 2) =>
        Mechanic.Client.DoAsync($"/api/mecanico/ordenes/{orderId}/diagnostico",
            new { diagnosticText = "Pastillas gastadas.", estimatedHours = hours });

    public Task DiagnoseAsync(int orderId, int hours, params (int PartId, int Quantity)[] parts) =>
        Chief.Client.DoAsync($"/api/jefe-taller/ordenes/{orderId}/diagnostico", new
        {
            assignedMechanicId = Mechanic.Id,
            estimatedDurationHours = hours,
            diagnosticNotes = "Cambiar pastillas delanteras.",
            requiredParts = parts.Select(p => new { partId = p.PartId, quantity = p.Quantity })
        });

    public async Task<int> QuoteAsync(int orderId) =>
        (await Reception.Client.PostAsync<Created>($"/api/ordenes/{orderId}/factura")).Id;

    public Task PayAsync(int invoiceId) =>
        Reception.Client.DoAsync($"/api/facturas/{invoiceId}/pagar", new { paymentMethodId = 1 });
}
