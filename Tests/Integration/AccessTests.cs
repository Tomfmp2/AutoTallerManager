using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using Domain.Constants;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Controllers;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.AspNetCore.Routing;
using Microsoft.Extensions.DependencyInjection;

namespace AutoTaller.Tests.Integration;

[Collection(WorkshopCollection.Name)]
public class AccessTests(WorkshopApi api)
{
    [Fact]
    public void Solo_las_rutas_de_entrada_son_publicas()
    {
        var open = api.Services.GetRequiredService<EndpointDataSource>().Endpoints
            .Where(e => e.Metadata.GetMetadata<ControllerActionDescriptor>() is not null)
            .Where(e => e.Metadata.GetMetadata<IAuthorizeData>() is null || e.Metadata.GetMetadata<IAllowAnonymous>() is not null)
            .Select(e => ((RouteEndpoint)e).RoutePattern.RawText)
            .Order();

        Assert.Equal(
            ["api/auth/google", "api/auth/login", "api/auth/refresh", "api/auth/register-google", "api/auth/register-public"], open);
    }

    [Theory]
    [InlineData(RoleNames.Customer, "/api/clientes")]
    [InlineData(RoleNames.Customer, "/api/vehiculos")]
    [InlineData(RoleNames.Customer, "/api/ordenes")]
    [InlineData(RoleNames.Customer, "/api/repuestos")]
    [InlineData(RoleNames.Customer, "/api/admin/usuarios")]
    [InlineData(RoleNames.Mechanic, "/api/clientes")]
    [InlineData(RoleNames.Mechanic, "/api/jefe-taller/mecanicos")] // un mecánico que no es jefe
    [InlineData(RoleNames.Mechanic, "/api/facturas/orden/1")]
    [InlineData(RoleNames.Receptionist, "/api/admin/usuarios")]
    [InlineData(RoleNames.Receptionist, "/api/admin/cambios")]
    [InlineData(RoleNames.Receptionist, "/api/mecanico/ordenes")]
    public async Task Cada_rol_ve_solo_lo_suyo(string role, string url)
    {
        var member = await api.NewMemberAsync(role);

        Assert.Equal(HttpStatusCode.Forbidden, (await member.Client.GetAsync(url)).StatusCode);
    }

    [Fact]
    public async Task Un_cliente_no_puede_ver_ni_decidir_sobre_lo_de_otro()
    {
        var workshop = await Workshop.OpenAsync(api);
        var (_, orderId) = await api.NewAppointmentAsync();
        await workshop.DiagnoseAsync(orderId, hours: 1);
        var invoiceId = await workshop.QuoteAsync(orderId);
        var vehicleId = await api.QueryAsync(async db => (await db.ServiceOrders.FindAsync(orderId))!.VehicleId);
        var stranger = (await api.NewMemberAsync(RoleNames.Customer)).Client;

        Assert.Empty(await stranger.GetAsync<List<Order>>("/api/cliente/ordenes"));
        Assert.Equal(HttpStatusCode.NotFound, (await stranger.GetAsync($"/api/cliente/ordenes/{orderId}/informes")).StatusCode);
        await stranger.FailAsync(HttpStatusCode.NotFound, $"/api/cliente/facturas/{invoiceId}/aprobar");
        await stranger.FailAsync(HttpStatusCode.NotFound, $"/api/cliente/facturas/{invoiceId}/rechazar", new { reason = "No." });
        await stranger.FailAsync(HttpStatusCode.NotFound, "/api/cliente/citas", new
        {
            vehicleId,
            serviceTypeId = await WorkshopApi.BrakeServiceIdAsync(stranger),
            scheduledDate = api.NextFreeSlot()
        });
    }

    [Fact]
    public async Task Un_mecanico_no_puede_trabajar_en_la_orden_de_otro()
    {
        var workshop = await Workshop.OpenAsync(api);
        var (_, orderId) = await api.NewAppointmentAsync();
        await workshop.AssignAsync(orderId);
        var other = await api.NewMemberAsync(RoleNames.Mechanic);

        await other.Client.FailAsync(HttpStatusCode.NotFound,
            $"/api/mecanico/ordenes/{orderId}/diagnostico", new { diagnosticText = "Nada.", estimatedHours = 1 });
    }

    [Theory]
    [InlineData(RoleNames.Admin)]
    [InlineData(RoleNames.Receptionist)]
    public async Task Recepcion_no_puede_crear_cuentas_con_mas_permisos(string role)
    {
        var reception = await api.NewMemberAsync(RoleNames.Receptionist);

        var message = await reception.Client.FailAsync(HttpStatusCode.BadRequest, "/api/auth/register", new
        {
            roleName = role, firstName = "A", lastName = "B", email = $"{Guid.NewGuid():N}@example.com", password = WorkshopApi.Password
        });

        Assert.Contains("Solo un administrador", message);
    }

    [Fact]
    public async Task El_error_al_entrar_no_dice_si_el_correo_existe()
    {
        var member = await api.NewMemberAsync(RoleNames.Customer);
        var client = api.CreateClient();

        var wrongPassword = await client.FailAsync(
            HttpStatusCode.Unauthorized, "/api/auth/login", new { email = member.Email, password = "otra" });
        var wrongEmail = await client.FailAsync(
            HttpStatusCode.Unauthorized, "/api/auth/login", new { email = "nadie@example.com", password = "otra" });

        Assert.Equal(wrongPassword, wrongEmail);
    }

    [Fact]
    public async Task El_token_de_renovacion_sirve_una_sola_vez_y_se_anula_al_salir()
    {
        var member = await api.NewMemberAsync(RoleNames.Customer);
        var client = api.CreateClient();
        var first = await RefreshTokenOf("/api/auth/login", new { email = member.Email.ToUpperInvariant(), password = WorkshopApi.Password });

        var second = await RefreshTokenOf("/api/auth/refresh", new { refreshToken = first });
        await client.FailAsync(HttpStatusCode.Unauthorized, "/api/auth/refresh", new { refreshToken = first });

        await member.Client.DoAsync("/api/auth/logout");
        await client.FailAsync(HttpStatusCode.Unauthorized, "/api/auth/refresh", new { refreshToken = second });

        async Task<string?> RefreshTokenOf(string url, object body) =>
            (await client.PostAsync<JsonElement>(url, body)).GetProperty("refreshToken").GetString();
    }

    [Fact]
    public async Task Una_cuenta_desactivada_no_puede_entrar_hasta_que_la_reactiven()
    {
        var member = await api.NewMemberAsync(RoleNames.Accountant);
        var login = new { email = member.Email, password = WorkshopApi.Password };

        (await api.Admin.DeleteAsync($"/api/admin/usuarios/{member.Id}")).EnsureSuccessStatusCode();
        await api.CreateClient().FailAsync(HttpStatusCode.Unauthorized, "/api/auth/login", login);

        (await api.Admin.PutAsJsonAsync($"/api/admin/usuarios/{member.Id}",
            new { firstName = "Ana", lastName = "Contreras", role = RoleNames.Accountant, isActive = true })).EnsureSuccessStatusCode();
        await api.CreateClient().DoAsync("/api/auth/login", login);
    }

    [Fact]
    public async Task El_administrador_no_puede_dejarse_por_fuera()
    {
        var users = await api.Admin.GetAsync<List<JsonElement>>("/api/admin/usuarios?searchTerm=admin@");
        var id = Assert.Single(users).GetProperty("id").GetInt32();

        Assert.Equal(HttpStatusCode.BadRequest, (await api.Admin.DeleteAsync($"/api/admin/usuarios/{id}")).StatusCode);
    }

    [Fact]
    public async Task Tras_varios_intentos_seguidos_hay_que_esperar()
    {
        using var strict = api.WithWebHostBuilder(host => host.UseSetting("RateLimits:CredentialsPerMinute", "3"));
        var client = strict.CreateClient();
        var guess = new { email = "admin@autotallermanager.com", password = "adivinando" };

        for (var attempt = 0; attempt < 3; attempt++)
            await client.FailAsync(HttpStatusCode.Unauthorized, "/api/auth/login", guess);

        Assert.Contains("Espera un minuto", await client.FailAsync(HttpStatusCode.TooManyRequests, "/api/auth/login", guess));
    }

    [Fact]
    public async Task Registrarse_crea_la_cuenta_y_no_admite_el_correo_dos_veces()
    {
        var client = api.CreateClient();
        var account = new
        {
            firstName = "Laura", lastName = "Gómez", email = $"{Guid.NewGuid():N}@example.com", password = WorkshopApi.Password,
            phone = $"32{Random.Shared.Next(10_000_000, 99_999_999)}", dateOfBirth = "1995-04-12"
        };

        await client.DoAsync("/api/auth/register-public", account);
        await client.DoAsync("/api/auth/login", new { account.email, account.password });

        Assert.Contains("ya tiene una cuenta", await client.FailAsync(HttpStatusCode.BadRequest, "/api/auth/register-public", account));
    }
}
