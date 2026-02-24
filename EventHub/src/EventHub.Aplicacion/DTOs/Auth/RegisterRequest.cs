using System.ComponentModel.DataAnnotations;

namespace EventHub.Aplicacion.DTOs.Auth;

public class RegisterRequest
{
    [Required, MaxLength(100)]
    public string NombreUsuario { get; set; } = string.Empty;

    [Required, EmailAddress, MaxLength(200)]
    public string Email { get; set; } = string.Empty;

    [Required, MinLength(6), MaxLength(200)]
    public string Password { get; set; } = string.Empty;
}