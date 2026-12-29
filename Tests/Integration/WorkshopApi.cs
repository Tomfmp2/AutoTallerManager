using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;
using Application.Abstractions;
using Domain.Rules;
using Infrastructure.Data.Context;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.AspNetCore.TestHost;
using Microsoft.Extensions.DependencyInjection;
using Testcontainers.PostgreSql;

namespace AutoTaller.Tests.Integration;

[CollectionDefinition(Name)]
public class WorkshopCollection : ICollectionFixture<WorkshopApi>
{
    public const string Name = "API sobre PostgreSQL";
}

/// <summary>La API real sobre un PostgreSQL real que se crea vacío para cada corrida.</summary>
public class WorkshopApi : WebApplicationFactory<Program>, IAsyncLifetime
{
    public const string Password = "Contrasena-de-prueba-1";

    private readonly PostgreSqlContainer _postgres = new PostgreSqlBuilder("postgres:16-alpine").Build();
    private int _sequence;

    public async Task InitializeAsync()
    {
        await _postgres.StartAsync();
        Admin = await LoginAsync("admin@autotallermanager.com");
    }

    async Task IAsyncLifetime.DisposeAsync()
    {
        await base.DisposeAsync();
        await _postgres.DisposeAsync();
    }

    public HttpClient Admin { get; private set; } = null!;

    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        builder.UseEnvironment("Testing");
        builder.UseSetting("ConnectionStrings:DefaultConnection", _postgres.GetConnectionString());
        builder.UseSetting("Seed:AdminPassword", Password);
        builder.ConfigureTestServices(services => services.AddSingleton<IGoogleAuthService, FakeGoogle>());
        builder.UseSetting("RateLimits:RequestsPerMinute", "100000");
        builder.UseSetting("RateLimits:CredentialsPerMinute", "100000");
    }

    public async Task<HttpClient> LoginAsync(string email)
    {
        var client = CreateClient();
        var session = await client.PostAsync<JsonElement>("/api/auth/login", new { email, password = Password });
        client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", session.GetProperty("token").GetString());
        return client;
    }

    /// <summary>Crea una cuenta nueva con ese rol y entra con ella.</summary>
    public async Task<Member> NewMemberAsync(string role, params string[] specialties)
    {
        var number = Interlocked.Increment(ref _sequence);
        var email = $"{role.ToLowerInvariant()}{number}@pruebas.example.com";
        var options = await Admin.GetAsync<List<Option>>("/api/catalogos/especialidades");
        var created = await Admin.PostAsync<Created>("/api/auth/register", new
        {
            roleName = role,
            firstName = role,
            lastName = $"Número {number}",
            email,
            password = Password,
            phone = $"31{number:D8}",
            specialtyIds = options.Where(o => specialties.Contains(o.Nombre)).Select(o => o.Id)
        });
        return new Member(created.Id, email, await LoginAsync(email));
    }

    /// <summary>Se registra por su cuenta: nadie comprobó que el correo sea suyo.</summary>
    public async Task<Member> SelfRegisterAsync()
    {
        var number = Interlocked.Increment(ref _sequence);
        var email = $"registro{number}@pruebas.example.com";
        var created = await CreateClient().PostAsync<Created>("/api/auth/register-public", new
        {
            firstName = "Laura", lastName = "Gómez", email, password = Password, phone = $"32{number:D8}", dateOfBirth = new DateTime(1990, 5, 20)
        });
        return new Member(created.Id, email, await LoginAsync(email));
    }

    public async Task<int> NewVehicleAsync(Member customer)
    {
        var catalogs = await customer.Client.GetAsync<JsonElement>("/api/catalogos/vehiculos");
        var vehicle = await customer.Client.PostAsync<Created>("/api/cliente/vehiculos", new
        {
            modelId = catalogs.GetProperty("models")[0].GetProperty("id").GetInt32(),
            colorId = catalogs.GetProperty("colors")[0].GetProperty("id").GetInt32(),
            anio = 2020,
            placa = $"TST{Interlocked.Increment(ref _sequence):D3}",
            kilometraje = 10_000
        });
        return vehicle.Id;
    }

    /// <summary>Un cliente con su vehículo pide una cita de cambio de frenos.</summary>
    public async Task<(Member Customer, int OrderId)> NewAppointmentAsync()
    {
        var customer = await NewMemberAsync("Cliente");
        var vehicleId = await NewVehicleAsync(customer);
        var order = await customer.Client.PostAsync<Created>("/api/cliente/citas", new
        {
            vehicleId,
            serviceTypeId = await BrakeServiceIdAsync(customer.Client),
            scheduledDate = NextFreeSlot(),
            observations = "Chilla al frenar."
        });
        return (customer, order.Id);
    }

    public static async Task<int> BrakeServiceIdAsync(HttpClient client)
    {
        var services = await client.GetAsync<List<JsonElement>>("/api/catalogos/servicios");
        return services.Single(s => s.GetProperty("name").GetString() == "Cambio de Frenos").GetProperty("id").GetInt32();
    }

    /// <summary>Un lunes distinto en cada llamada, para que las pruebas no se quiten los mecánicos entre sí.</summary>
    public DateTime NextFreeSlot()
    {
        var day = WorkshopSchedule.ToLocal(DateTime.UtcNow).Date.AddDays(1);
        while (day.DayOfWeek != DayOfWeek.Monday)
            day = day.AddDays(1);
        return WorkshopSchedule.ToUtc(day.AddDays(7 * Interlocked.Increment(ref _sequence)).AddHours(9));
    }

    public async Task<T> QueryAsync<T>(Func<AutoTallerDbContext, Task<T>> query)
    {
        using var scope = Services.CreateScope();
        return await query(scope.ServiceProvider.GetRequiredService<AutoTallerDbContext>());
    }
}

/// <summary>Google de mentira: el token es el propio correo ya verificado.</summary>
internal class FakeGoogle : IGoogleAuthService
{
    public Task<GoogleProfile?> GetProfileAsync(string accessToken, CancellationToken cancellationToken = default) =>
        Task.FromResult<GoogleProfile?>(new GoogleProfile(accessToken, "Laura", "Gómez"));
}

public record Member(int Id, string Email, HttpClient Client);

public record Created(int Id);

public record Option(int Id, string Nombre);

public record Error(string Message);

public record Order(
    int Id, string Estado, string? Descripcion, string? MecanicoNombre, DateTime? FechaInicio, DateTime? FechaEntregaEstimada,
    DateTime? FechaEntrega, int? FacturaId, string? EstadoFactura, decimal? TotalFactura);

public record Change(string? Usuario, string Accion, List<FieldChange> Campos);

public record FieldChange(string Campo, string? Antes, string? Despues);

public record Page<T>(List<T> Items, int TotalCount);

public static class HttpClientExtensions
{
    public static async Task<T> GetAsync<T>(this HttpClient client, string url) => await Read<T>(await client.GetAsync(url));

    public static async Task<T> PostAsync<T>(this HttpClient client, string url, object? body = null) =>
        await Read<T>(await client.PostAsJsonAsync(url, body ?? new { }));

    /// <summary>Hace la petición y exige que salga bien.</summary>
    public static async Task DoAsync(this HttpClient client, string url, object? body = null) =>
        await EnsureSuccess(await client.PostAsJsonAsync(url, body ?? new { }));

    /// <summary>Hace la petición, exige que falle con ese código y devuelve el mensaje.</summary>
    public static async Task<string> FailAsync(this HttpClient client, System.Net.HttpStatusCode expected, string url, object? body = null)
    {
        var response = await client.PostAsJsonAsync(url, body ?? new { });
        Assert.Equal(expected, response.StatusCode);
        return (await response.Content.ReadFromJsonAsync<Error>())!.Message;
    }

    private static async Task<T> Read<T>(HttpResponseMessage response)
    {
        await EnsureSuccess(response);
        return (await response.Content.ReadFromJsonAsync<T>())!;
    }

    private static async Task EnsureSuccess(HttpResponseMessage response)
    {
        if (!response.IsSuccessStatusCode)
            Assert.Fail($"{response.RequestMessage!.Method} {response.RequestMessage.RequestUri!.PathAndQuery} respondió " +
                        $"{(int)response.StatusCode}: {await response.Content.ReadAsStringAsync()}");
    }
}
