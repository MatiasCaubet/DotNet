using System.ComponentModel.DataAnnotations;

namespace EventHub.Aplicacion.DTOs.Eventos;

public class EventoUpdateRequest
{
    [Required, MaxLength(200)]
    public string NombreEvento { get; set; } = string.Empty;

    [MaxLength(2000)]
    public string? Descripcion { get; set; }

    [Required, MaxLength(200)]
    public string Lugar { get; set; } = string.Empty;

    [Required]
    public DateTime FechaHoraInicio { get; set; }

    [Required]
    public DateTime FechaHoraFinal { get; set; }

    [Range(1, 1_000_000)]
    public int Capacidad { get; set; }
}
