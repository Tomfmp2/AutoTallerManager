namespace Application.Features.Usuarios.DTOs;

public class LoginResponseDto
{
    public string Token { get; set; } = null!;
    public DateTime ExpirationTime { get; set; }
    public string RefreshToken { get; set; } = null!;
    public int UserId { get; set; }
    public string Nombre { get; set; } = null!;
    public string Email { get; set; } = null!;
    public string Rol { get; set; } = null!;
    public bool EsJefeTaller { get; set; }
}
