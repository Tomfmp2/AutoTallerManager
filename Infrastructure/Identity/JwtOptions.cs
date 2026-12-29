using System.Text;
using Microsoft.IdentityModel.Tokens;

namespace Infrastructure.Identity;

public class JwtOptions
{
    public const string Section = "Jwt";
    public const int MinimumKeyBytes = 32;

    /// <summary>Clave con la que se firman los tokens. Si falta, se crea una al arrancar.</summary>
    public string Key { get; set; } = string.Empty;
    public string Issuer { get; set; } = "AutoTallerManager";
    public string Audience { get; set; } = "AutoTallerManager";
    public int AccessTokenMinutes { get; set; } = 15;

    public SymmetricSecurityKey SigningKey => new(Encoding.UTF8.GetBytes(Key));
}
