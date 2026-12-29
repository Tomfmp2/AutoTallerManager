using Application.Abstractions;
using Infrastructure.Data;
using Infrastructure.Data.Context;
using Infrastructure.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructureServices(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddDbContext<AutoTallerDbContext>(options => options
            .UseNpgsql(
                configuration.GetConnectionString("DefaultConnection"),
                // Una consulta por colección: juntar repuestos, dueños y conceptos en una sola multiplica las filas
                npgsql => npgsql.UseQuerySplittingBehavior(QuerySplittingBehavior.SplitQuery))
            // Es a propósito: lo dado de baja se oculta al buscar, y las consultas de historial quitan el filtro
            .ConfigureWarnings(warnings => warnings.Ignore(
                CoreEventId.PossibleIncorrectRequiredNavigationWithQueryFilterInteractionWarning)));
        services.AddScoped<IApplicationDbContext>(provider => provider.GetRequiredService<AutoTallerDbContext>());
        services.AddScoped<DbInitializer>();

        services.AddScoped<IJwtService, JwtService>();
        services.AddScoped<IPasswordHasher, PasswordHasher>();
        services.AddScoped<IGoogleAuthService, GoogleAuthService>();

        return services;
    }
}
