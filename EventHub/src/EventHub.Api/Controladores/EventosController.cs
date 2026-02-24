using EventHub.Api.Seguridad;
using EventHub.Aplicacion.DTOs.Eventos;
using EventHub.Aplicacion.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace EventHub.Api.Controladores;

[ApiController]
[Route("api/eventos")]
public class EventosController : ControllerBase
{
    private readonly EventoService _service;

    public EventosController(EventoService service)
    {
        _service = service;
    }

    [Authorize(Roles = "Admin")]
    [HttpPost]
    public async Task<ActionResult<EventoResponse>> Crear([FromBody] EventoCreateRequest req, CancellationToken ct)
    {
        var creadorId = User.GetUserId();
        var evento = await _service.CrearAsync(req, creadorId, ct);
        var response = EventoResponse.From(evento);
        return CreatedAtAction(nameof(ObtenerPorId), new { id = response.Id }, response);
    }

    [HttpGet("{id:guid}")]
    public async Task<ActionResult<EventoResponse>> ObtenerPorId(Guid id, CancellationToken ct)
    {
        var evento = await _service.ObtenerAsync(id, ct);
        if (evento is null)
            throw new KeyNotFoundException($"Evento {id} no encontrado");

        return Ok(EventoResponse.From(evento));
    }

    [Authorize(Roles = "Admin")]
    [HttpPut("{id:guid}")]
    public async Task<ActionResult<EventoResponse>> Actualizar(Guid id, [FromBody] EventoUpdateRequest req, CancellationToken ct)
    {
        var evento = await _service.ActualizarAsync(id, req, ct);
        return Ok(EventoResponse.From(evento));
    }

    [Authorize(Roles = "Admin")]
    [HttpDelete("{id:guid}")]
    public async Task<IActionResult> Eliminar(Guid id, CancellationToken ct)
    {
        await _service.EliminarAsync(id, ct);
        return NoContent();
    }

    [HttpGet]
    public async Task<IActionResult> Listar([FromQuery] EventoQuery query, CancellationToken ct)
    {
        var result = await _service.ListarAsync(query, ct);
        return Ok(result);
    }
}
