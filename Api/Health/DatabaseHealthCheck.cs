using Infrastructure.Data.Context;
using Microsoft.Extensions.Diagnostics.HealthChecks;

namespace Api.Health;

public class DatabaseHealthCheck(AutoTallerDbContext db) : IHealthCheck
{
    public async Task<HealthCheckResult> CheckHealthAsync(HealthCheckContext context, CancellationToken cancellationToken = default) =>
        await db.Database.CanConnectAsync(cancellationToken)
            ? HealthCheckResult.Healthy()
            : HealthCheckResult.Unhealthy("No hay conexión con la base de datos.");
}
