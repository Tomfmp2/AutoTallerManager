using System.Text.Json.Serialization;

namespace Application.Features.Usuarios.DTOs;

public class LoginResponseDto
{
    public string Token { get; set; } = null!;
    public DateTime ExpirationTime { get; set; }
    /// <summary>No sale en la respuesta: la API lo entrega en una cookie.</summary>
    [JsonIgnore]
    public string RefreshToken { get; set; } = null!;
    [JsonIgnore]
    public DateTime RefreshTokenExpirationTime { get; set; }
    public int UserId { get; set; }
    public string Nombre { get; set; } = null!;
    public string Email { get; set; } = null!;
    public string Rol { get; set; } = null!;
    public bool EsJefeTaller { get; set; }
}
