namespace Api.Security;

/// <summary>
/// El token de renovación viaja en una cookie que el JavaScript de la página no puede leer:
/// si alguien lograra inyectar código en la web, no podría llevarse la sesión.
/// </summary>
public static class RefreshTokenCookie
{
    public const string Name = "autotaller_refresh";
    private const string Path = "/api/auth";

    public static string? Read(HttpRequest request) => request.Cookies[Name];

    public static void Write(HttpContext http, string token, DateTime expiresAt) =>
        http.Response.Cookies.Append(Name, token, Options(http, expiresAt));

    public static void Delete(HttpContext http) => http.Response.Cookies.Delete(Name, Options(http, expiresAt: null));

    private static CookieOptions Options(HttpContext http, DateTime? expiresAt) => new()
    {
        HttpOnly = true,
        Secure = http.Request.IsHttps || !AllowsHttp(http),
        SameSite = SameSiteMode.Strict,
        Path = Path,
        Expires = expiresAt
    };

    // Solo para abrir la aplicación en el propio equipo, sin certificado.
    private static bool AllowsHttp(HttpContext http) =>
        http.RequestServices.GetRequiredService<IConfiguration>().GetValue<bool>("Session:AllowHttp");
}
