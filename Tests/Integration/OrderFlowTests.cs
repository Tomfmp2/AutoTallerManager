using System.Net;
using System.Text.Json;
using Domain.Constants;
using Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace AutoTaller.Tests.Integration;

[Collection(WorkshopCollection.Name)]
public class OrderFlowTests(WorkshopApi api)
{
    [Fact]
    public async Task Una_orden_recorre_el_taller_de_la_cita_a_la_entrega()
    {
        var workshop = await Workshop.OpenAsync(api);
        var padsId = await workshop.NewPartAsync(price: 160_000, stock: 5);
        var (customer, orderId) = await api.NewAppointmentAsync();
        await AssertStatus(OrderStatusNames.Pending);

        // El jefe confirma la cita y el mecánico envía su diagnóstico
        await workshop.AssignAsync(orderId);
        await AssertStatus(OrderStatusNames.Scheduled);
        await workshop.InspectAsync(orderId);
        await AssertStatus(OrderStatusNames.UnderReview);
        await workshop.DiagnoseAsync(orderId, hours: 3, (padsId, 2));
        await AssertStatus(OrderStatusNames.Diagnosed);

        // La factura se arma sola: 3 h a $52.000, dos juegos de $160.000 e IVA
        var invoiceId = await workshop.QuoteAsync(orderId);
        var order = await AssertStatus(OrderStatusNames.AwaitingApproval);
        Assert.Equal(566_440m, order.TotalFactura);

        // Sin el visto bueno del dueño no se recibe el pago
        var refusal = await workshop.Reception.Client.FailAsync(
            HttpStatusCode.BadRequest, $"/api/facturas/{invoiceId}/pagar", new { paymentMethodId = 1 });
        Assert.Contains("Por aprobar", refusal);
        await customer.Client.DoAsync($"/api/cliente/facturas/{invoiceId}/aprobar");
        await AssertStatus(OrderStatusNames.AwaitingPayment);

        // El pago saca los repuestos del inventario y pasa el vehículo a reparación
        Assert.Equal(5, await workshop.StockAsync(padsId));
        await workshop.PayAsync(invoiceId);
        Assert.Equal(3, await workshop.StockAsync(padsId));
        await AssertStatus(OrderStatusNames.InProgress);

        // Reparación
        var mechanic = workshop.Mechanic.Client;
        await mechanic.FailAsync(HttpStatusCode.BadRequest, $"/api/mecanico/ordenes/{orderId}/terminar", new { finalReport = "Listo." });
        await mechanic.DoAsync($"/api/mecanico/ordenes/{orderId}/iniciar");
        var started = await workshop.GetAsync(orderId);
        await mechanic.DoAsync($"/api/mecanico/ordenes/{orderId}/avance", new { reportText = "Rueda izquierda lista." });
        await mechanic.DoAsync($"/api/mecanico/ordenes/{orderId}/mas-tiempo", new { extraHours = 2, reason = "Un tornillo oxidado." });
        Assert.Equal(started.FechaEntregaEstimada!.Value.AddHours(2), (await workshop.GetAsync(orderId)).FechaEntregaEstimada);
        await mechanic.DoAsync($"/api/mecanico/ordenes/{orderId}/terminar", new { finalReport = "Pastillas cambiadas y probadas." });
        await AssertStatus(OrderStatusNames.Completed);

        await workshop.Reception.Client.DoAsync($"/api/ordenes/{orderId}/entregar");
        Assert.NotNull((await AssertStatus(OrderStatusNames.Delivered)).FechaEntrega);

        // El cliente se enteró de cada paso y puede leer los informes
        var notices = await customer.Client.GetAsync<List<JsonElement>>("/api/notificaciones");
        string[] titles =
        [
            "Cita confirmada", "Diagnóstico listo", "Factura lista", "Pago recibido", "Mantenimiento iniciado",
            "Tu vehículo tardará un poco más", "Tu vehículo está listo"
        ];
        Assert.Equal(titles, notices.Select(n => n.GetProperty("title").GetString()).Reverse());
        Assert.Equal(5, (await customer.Client.GetAsync<List<JsonElement>>($"/api/cliente/ordenes/{orderId}/informes")).Count);

        async Task<Order> AssertStatus(string expected)
        {
            var current = await workshop.GetAsync(orderId);
            Assert.Equal(expected, current.Estado);
            return current;
        }
    }

    [Fact]
    public async Task Sin_la_cita_confirmada_el_mecanico_no_puede_enviar_un_diagnostico()
    {
        var workshop = await Workshop.OpenAsync(api);
        var (_, orderId) = await api.NewAppointmentAsync();
        await api.QueryAsync(db => db.ServiceOrders.Where(o => o.Id == orderId)
            .ExecuteUpdateAsync(s => s.SetProperty(o => o.MechanicId, workshop.Mechanic.Id)));

        var message = await workshop.Mechanic.Client.FailAsync(HttpStatusCode.BadRequest,
            $"/api/mecanico/ordenes/{orderId}/diagnostico", new { diagnosticText = "Pastillas gastadas.", estimatedHours = 2 });

        Assert.Contains("Pendiente", message);
    }

    [Fact]
    public async Task Una_factura_rechazada_vuelve_al_jefe_con_sus_repuestos_y_se_calcula_otra_vez()
    {
        var workshop = await Workshop.OpenAsync(api);
        var (customer, orderId) = await api.NewAppointmentAsync();
        await workshop.DiagnoseAsync(orderId, hours: 3, (await workshop.NewPartAsync(160_000, 5), 1));
        var invoiceId = await workshop.QuoteAsync(orderId);

        await customer.Client.DoAsync($"/api/cliente/facturas/{invoiceId}/rechazar", new { reason = "Muy caro." });
        var rejected = await workshop.GetAsync(orderId);
        Assert.Equal(OrderStatusNames.UnderReview, rejected.Estado);
        Assert.Contains("Muy caro.", rejected.Descripcion);
        var diagnosis = (await workshop.Chief.Client.GetAsync<List<JsonElement>>($"/api/ordenes/{orderId}/informes"))
            .Last(r => r.GetProperty("esDiagnostico").GetBoolean());
        Assert.Equal(1, Assert.Single(diagnosis.GetProperty("repuestos").EnumerateArray()).GetProperty("cantidad").GetInt32());

        await workshop.DiagnoseAsync(orderId, hours: 1);
        Assert.Equal(invoiceId, await workshop.QuoteAsync(orderId));
        Assert.Equal(61_880m, (await workshop.GetAsync(orderId)).TotalFactura);
    }

    [Fact]
    public async Task Si_otra_orden_gasto_el_repuesto_el_pago_no_se_confirma()
    {
        var workshop = await Workshop.OpenAsync(api);
        var partId = await workshop.NewPartAsync(price: 50_000, stock: 1);
        var first = await ReadyToPayAsync();
        var second = await ReadyToPayAsync();

        await workshop.PayAsync(first.InvoiceId);
        var message = await workshop.Reception.Client.FailAsync(
            HttpStatusCode.BadRequest, $"/api/facturas/{second.InvoiceId}/pagar", new { paymentMethodId = 1 });

        Assert.Contains("se necesitan 1 y quedan 0", message);
        Assert.Equal(0, await workshop.StockAsync(partId));
        Assert.Equal(OrderStatusNames.AwaitingPayment, (await workshop.GetAsync(second.OrderId)).Estado);

        async Task<(int OrderId, int InvoiceId)> ReadyToPayAsync()
        {
            var (customer, orderId) = await api.NewAppointmentAsync();
            await workshop.DiagnoseAsync(orderId, hours: 1, (partId, 1));
            var invoiceId = await workshop.QuoteAsync(orderId);
            await customer.Client.DoAsync($"/api/cliente/facturas/{invoiceId}/aprobar");
            return (orderId, invoiceId);
        }
    }

    [Fact]
    public async Task Dos_pagos_a_la_vez_solo_cobran_una_vez()
    {
        var workshop = await Workshop.OpenAsync(api);
        var partId = await workshop.NewPartAsync(price: 50_000, stock: 10);
        var (customer, orderId) = await api.NewAppointmentAsync();
        await workshop.DiagnoseAsync(orderId, hours: 1, (partId, 1));
        var invoiceId = await workshop.QuoteAsync(orderId);
        await customer.Client.DoAsync($"/api/cliente/facturas/{invoiceId}/aprobar");

        var responses = await Task.WhenAll(Enumerable.Range(0, 5).Select(_ =>
            workshop.Reception.Client.PostAsync($"/api/facturas/{invoiceId}/pagar",
                new StringContent("""{"paymentMethodId":1}""", System.Text.Encoding.UTF8, "application/json"))));

        Assert.Single(responses, r => r.IsSuccessStatusCode);
        Assert.All(responses.Where(r => !r.IsSuccessStatusCode),
            r => Assert.Contains(r.StatusCode, new[] { HttpStatusCode.Conflict, HttpStatusCode.BadRequest }));
        Assert.Equal(9, await workshop.StockAsync(partId));
    }

    [Fact]
    public async Task Un_vehiculo_no_puede_tener_dos_ordenes_abiertas()
    {
        await Workshop.OpenAsync(api);
        var (customer, _) = await api.NewAppointmentAsync();
        var vehicles = await customer.Client.GetAsync<List<Created>>("/api/cliente/vehiculos");

        var message = await customer.Client.FailAsync(HttpStatusCode.BadRequest, "/api/cliente/citas", new
        {
            vehicleId = vehicles[0].Id,
            serviceTypeId = await WorkshopApi.BrakeServiceIdAsync(customer.Client),
            scheduledDate = api.NextFreeSlot()
        });

        Assert.Contains("ya tiene una orden abierta", message);
    }

    [Fact]
    public async Task Cada_cambio_guarda_quien_lo_hizo_y_que_decia_antes()
    {
        var workshop = await Workshop.OpenAsync(api);
        var (_, orderId) = await api.NewAppointmentAsync();
        await workshop.AssignAsync(orderId);

        var changes = await api.Admin.GetAsync<Page<Change>>($"/api/admin/cambios?entidad=ServiceOrder&registroId={orderId}");

        Assert.Equal(["UPDATE", "CREATE"], changes.Items.Select(c => c.Accion));
        var assigned = changes.Items[0];
        Assert.Equal(await NameOf(workshop.Chief), assigned.Usuario);
        Assert.Contains(new FieldChange("Estado", "Pendiente", "Programada"), assigned.Campos);
        Assert.Contains(new FieldChange("Mecánico", null, await NameOf(workshop.Mechanic)), assigned.Campos);

        Task<string> NameOf(Member member) => api.QueryAsync(db =>
            db.Users.Where(u => u.Id == member.Id).Select(u => u.Person!.FirstName + " " + u.Person.LastName).SingleAsync());
    }

    [Fact]
    public async Task El_historial_no_guarda_contrasenas_ni_tokens()
    {
        await api.NewMemberAsync(RoleNames.Customer);

        var values = await api.QueryAsync(db => db.Audits
            .Where(a => a.AffectedEntity == nameof(User) && a.NewValues != null).Select(a => a.NewValues!).ToListAsync());

        Assert.NotEmpty(values);
        Assert.All(values, v =>
        {
            Assert.DoesNotContain(nameof(User.PasswordHash), v);
            Assert.DoesNotContain(nameof(User.RefreshToken), v);
        });
    }
}
