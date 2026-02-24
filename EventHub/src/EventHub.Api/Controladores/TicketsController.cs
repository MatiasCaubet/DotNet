using EventHub.Api.Seguridad;
using EventHub.Aplicacion.DTOs.Tickets;
using EventHub.Aplicacion.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace EventHub.Api.Controladores;

[ApiController]
[Route("api")]
public class TicketsController : ControllerBase
{
    private readonly TicketService _tickets;

    public TicketsController(TicketService tickets)
    {
        _tickets = tickets;
    }

    [Authorize]
    [HttpPost("eventos/{eventoId:guid}/tickets")]
    public async Task<ActionResult<TicketResponse>> Comprar(Guid eventoId, CancellationToken ct)
    {
        var userId = User.GetUserId();
        var response = await _tickets.ComprarAsync(eventoId, userId, ct);
        return Created("/api/usuarios/me/tickets", response);
    }

    [Authorize]
    [HttpGet("usuarios/me/tickets")]
    public async Task<ActionResult<IReadOnlyList<TicketResponse>>> MisTickets(CancellationToken ct)
    {
        var userId = User.GetUserId();
        return Ok(await _tickets.ListarPorUsuarioAsync(userId, ct));
    }
}
