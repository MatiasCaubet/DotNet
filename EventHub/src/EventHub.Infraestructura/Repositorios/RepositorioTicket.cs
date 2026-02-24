using System.Data;
using EventHub.Aplicacion.Interfaces.Repositories;
using EventHub.Dominio;
using EventHub.Dominio.Excepciones;
using Microsoft.EntityFrameworkCore;

namespace EventHub.Infraestructura.Repositorios;

public class RepositorioTicket : IRepositorioTicket
{
    private readonly EventHubDbContext _db;

    public RepositorioTicket(EventHubDbContext db)
    {
        _db = db;
    }

    public async Task<Ticket> ComprarAsync(Guid eventoId, Guid usuarioId, CancellationToken ct)
    {
        await using var tx = await _db.Database.BeginTransactionAsync(IsolationLevel.Serializable, ct);

        var evento = await _db.Eventos.AsTracking().FirstOrDefaultAsync(e => e.Id == eventoId, ct);
        if (evento is null)
            throw new KeyNotFoundException($"Evento {eventoId} no encontrado");

        var ocupados = await _db.Tickets.CountAsync(
            t => t.IdEvento == eventoId && t.Status != TicketStatus.Cancelado,
            ct);

        if (ocupados >= evento.Capacidad)
            throw new CapacidadAgotada(eventoId);

        var ticket = new Ticket(eventoId, usuarioId);
        _db.Tickets.Add(ticket);
        await _db.SaveChangesAsync(ct);

        await tx.CommitAsync(ct);
        return ticket;
    }

    public async Task<IReadOnlyList<Ticket>> ListarPorUsuarioAsync(Guid usuarioId, CancellationToken ct)
    {
        return await _db.Tickets
            .AsNoTracking()
            .Where(t => t.IdUsuario == usuarioId)
            .OrderByDescending(t => t.FechaCreacion)
            .ToListAsync(ct);
    }
}
