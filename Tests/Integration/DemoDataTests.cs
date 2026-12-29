using Domain.Rules;
using Infrastructure.Data.Context;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Testcontainers.PostgreSql;

namespace AutoTaller.Tests.Integration;

public class DemoDataTests : IAsyncLifetime
{
    private readonly PostgreSqlContainer _postgres = new PostgreSqlBuilder("postgres:16-alpine").Build();

    public Task InitializeAsync() => _postgres.StartAsync();

    public Task DisposeAsync() => _postgres.DisposeAsync().AsTask();

    [Fact]
    public async Task Los_datos_de_ejemplo_traen_una_orden_en_cada_estado_y_solo_se_cargan_una_vez()
    {
        Assert.Equal(OrderWorkflow.Statuses.Order(), await StartAndReadStatusesAsync());
        var orders = await CountOrdersAsync();

        await StartAndReadStatusesAsync();

        Assert.Equal(orders, await CountOrdersAsync());
    }

    private Task<List<string>> StartAndReadStatusesAsync() => WithDatabaseAsync(async db =>
        (await db.ServiceOrders.Select(o => o.OrderStatus!.Name).Distinct().ToListAsync()).Order().ToList());

    private Task<int> CountOrdersAsync() => WithDatabaseAsync(db => db.ServiceOrders.CountAsync());

    private async Task<T> WithDatabaseAsync<T>(Func<AutoTallerDbContext, Task<T>> query)
    {
        await using var app = new WebApplicationFactory<Program>().WithWebHostBuilder(host =>
        {
            host.UseEnvironment("Testing");
            host.UseSetting("ConnectionStrings:DefaultConnection", _postgres.GetConnectionString());
            host.UseSetting("Seed:Demo", "true");
        });
        using var scope = app.Services.CreateScope();
        return await query(scope.ServiceProvider.GetRequiredService<AutoTallerDbContext>());
    }
}
