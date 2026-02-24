using EventHub.Dominio;

namespace EventHub.Aplicacion.DTOs.Eventos;

public class EventoResponse
{
    public Guid Id { get; set; }
    public string NombreEvento { get; set; } = string.Empty;
    public string? Descripcion { get; set; }
    public string Lugar { get; set; } = string.Empty;
    public DateTime FechaHoraInicio { get; set; }
    public DateTime FechaHoraFinal { get; set; }
    public int Capacidad { get; set; }
    public Guid CreadoPorId { get; set; }

    public static EventoResponse From(Evento evento) => new()
    {
        Id = evento.Id,
        NombreEvento = evento.NombreEvento,
        Descripcion = evento.Descripcion,
        Lugar = evento.Lugar,
        FechaHoraInicio = evento.FechaHoraInicio,
        FechaHoraFinal = evento.FechaHoraFinal,
        Capacidad = evento.Capacidad,
        CreadoPorId = evento.CreadoPorId
    };
}
