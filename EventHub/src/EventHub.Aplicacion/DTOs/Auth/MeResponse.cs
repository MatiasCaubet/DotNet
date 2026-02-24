namespace EventHub.Aplicacion.DTOs.Auth;

public class MeResponse
{
    public Guid UserId { get; set; }
    public string Email { get; set; } = string.Empty;
    public string Rol { get; set; } = string.Empty;
}