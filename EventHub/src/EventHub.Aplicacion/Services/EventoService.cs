using EventHub.Aplicacion.DTOs.Comun;
using EventHub.Aplicacion.DTOs.Eventos;
using EventHub.Aplicacion.Interfaces.Repositories;
using EventHub.Dominio;
using Microsoft.Extensions.Logging;

namespace EventHub.Aplicacion.Services;

public class EventoService
{
    private readonly IRepositorioEvento _repo;
    private readonly ILogger<EventoService> _logger;

    public EventoService(IRepositorioEvento repo, ILogger<EventoService> logger)
    {
        _repo = repo;
        _logger = logger;
    }

    public async Task<Evento> CrearAsync(EventoCreateRequest req, Guid creadorId, CancellationToken ct)
    {
        var evento = new Evento(
            req.NombreEvento,
            req.Descripcion,
            req.Lugar,
            req.FechaHoraInicio,
            req.FechaHoraFinal,
            req.Capacidad,
            creadorId);

        await _repo.AddAsync(evento, ct);
        await _repo.SaveChangesAsync(ct);

        _logger.LogInformation("Evento creado {EventoId} por {UserId}", evento.Id, creadorId);

        return evento;
    }

    public Task<Evento?> ObtenerAsync(Guid id, CancellationToken ct) => _repo.GetByIdAsync(id, ct);

    public async Task<Evento> ActualizarAsync(Guid id, EventoUpdateRequest req, CancellationToken ct)
    {
        var evento = await _repo.GetTrackedByIdAsync(id, ct);
        if (evento is null)
            throw new KeyNotFoundException($"Evento {id} no encontrado");

        evento.Actualizar(
            req.NombreEvento,
            req.Descripcion,
            req.Lugar,
            req.FechaHoraInicio,
            req.FechaHoraFinal,
            req.Capacidad);

        await _repo.SaveChangesAsync(ct);
        _logger.LogInformation("Evento actualizado {EventoId}", id);

        return evento;
    }

    public async Task EliminarAsync(Guid id, CancellationToken ct)
    {
        var evento = await _repo.GetTrackedByIdAsync(id, ct);
        if (evento is null)
            throw new KeyNotFoundException($"Evento {id} no encontrado");

        await _repo.DeleteAsync(evento, ct);
        await _repo.SaveChangesAsync(ct);

        _logger.LogInformation("Evento eliminado {EventoId}", id);
    }

    public async Task<ResultadosPaginados<EventoResponse>> ListarAsync(EventoQuery query, CancellationToken ct)
    {
        var pagina = query.Pagina < 1 ? 1 : query.Pagina;
        var tamanioPagina = query.TamanioPagina < 1 ? 10 : query.TamanioPagina;
        if (tamanioPagina > 100)
            tamanioPagina = 100;

        var (items, total) = await _repo.SearchAsync(
            query.Buscar,
            query.Lugar,
            query.Desde,
            query.Hasta,
            query.SortBy,
            query.SortDir,
            pagina,
            tamanioPagina,
            ct);

        var response = items.Select(EventoResponse.From).ToList();
        return new ResultadosPaginados<EventoResponse>(response, total, pagina, tamanioPagina);
    }
}
