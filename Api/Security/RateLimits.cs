using System.Threading.RateLimiting;
using Api.Errors;

namespace Api.Security;

public static class RateLimits
{
    /// <summary>Donde se podría adivinar una contraseña a fuerza de repetir. Renovar la sesión no cuenta: su token no se adivina.</summary>
    public const string Credentials = nameof(Credentials);

    private const int DefaultRequestsPerMinute = 300;
    private const int DefaultCredentialsPerMinute = 10;

    public static IServiceCollection AddRequestLimits(this IServiceCollection services, IConfiguration configuration)
    {
        var requests = configuration.GetValue("RateLimits:RequestsPerMinute", DefaultRequestsPerMinute);
        var credentials = configuration.GetValue("RateLimits:CredentialsPerMinute", DefaultCredentialsPerMinute);

        return services.AddRateLimiter(options =>
        {
            options.RejectionStatusCode = StatusCodes.Status429TooManyRequests;
            options.OnRejected = async (context, cancellationToken) => await context.HttpContext.Response.WriteAsJsonAsync(
                new ApiError("Demasiados intentos. Espera un minuto y vuelve a probar."), cancellationToken);
            options.GlobalLimiter = PartitionedRateLimiter.Create<HttpContext, string>(http => PerMinute(ClientOf(http), requests));
            options.AddPolicy(Credentials, http => PerMinute(ClientOf(http), credentials));
        });
    }

    private static string ClientOf(HttpContext http) => http.Connection.RemoteIpAddress?.ToString() ?? "desconocido";

    private static RateLimitPartition<string> PerMinute(string client, int limit) =>
        RateLimitPartition.GetFixedWindowLimiter(client, _ => new FixedWindowRateLimiterOptions
        {
            PermitLimit = limit,
            Window = TimeSpan.FromMinutes(1)
        });
}
