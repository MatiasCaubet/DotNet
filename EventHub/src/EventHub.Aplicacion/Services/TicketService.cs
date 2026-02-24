using EventHub.Aplicacion.DTOs.Tickets;
using EventHub.Aplicacion.Interfaces.Repositories;

namespace EventHub.Aplicacion.Services;

public class TicketService
{
    private readonly IRepositorioTicket _repo;

    public TicketService(IRepositorioTicket repo)
    {
        _repo = repo;
    }

    public async Task<TicketResponse> ComprarAsync(Guid eventoId, Guid usuarioId, CancellationToken ct)
    {
        var ticket = await _repo.ComprarAsync(eventoId, usuarioId, ct);
        return TicketResponse.From(ticket);
    }

    public async Task<IReadOnlyList<TicketResponse>> ListarPorUsuarioAsync(Guid usuarioId, CancellationToken ct)
    {
        var tickets = await _repo.ListarPorUsuarioAsync(usuarioId, ct);
        return tickets.Select(TicketResponse.From).ToList();
    }
}
