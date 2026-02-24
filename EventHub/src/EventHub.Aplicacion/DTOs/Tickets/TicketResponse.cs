using EventHub.Dominio;

namespace EventHub.Aplicacion.DTOs.Tickets;

public class TicketResponse
{
    public Guid Id { get; set; }
    public Guid EventoId { get; set; }
    public Guid UsuarioId { get; set; }
    public DateTime FechaCompraUtc { get; set; }
    public TicketStatus Estado { get; set; }

    public static TicketResponse From(Ticket ticket) => new()
    {
        Id = ticket.Id,
        EventoId = ticket.IdEvento,
        UsuarioId = ticket.IdUsuario,
        FechaCompraUtc = ticket.FechaCreacion,
        Estado = ticket.Status
    };
}
