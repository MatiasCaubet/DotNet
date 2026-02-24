using EventHub.Dominio;

namespace EventHub.Aplicacion.Interfaces.Repositories;

public interface IRepositorioTicket
{
    Task<Ticket> ComprarAsync(Guid eventoId, Guid usuarioId, CancellationToken ct);
    Task<IReadOnlyList<Ticket>> ListarPorUsuarioAsync(Guid usuarioId, CancellationToken ct);
}