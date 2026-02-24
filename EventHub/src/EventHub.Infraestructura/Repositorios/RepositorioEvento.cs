using EventHub.Aplicacion.DTOs.Eventos;
using EventHub.Aplicacion.Interfaces.Repositories;
using EventHub.Dominio;
using Microsoft.EntityFrameworkCore;

namespace EventHub.Infraestructura.Repositorios;

public class RepositorioEvento : IRepositorioEvento
{
    private readonly EventHubDbContext _db;

    public RepositorioEvento(EventHubDbContext db)
    {
        _db = db;
    }

    public Task AddAsync(Evento evento, CancellationToken ct = default) => _db.Eventos.AddAsync(evento, ct).AsTask();

    public Task<Evento?> GetByIdAsync(Guid id, CancellationToken ct = default) =>
        _db.Eventos.AsNoTracking().FirstOrDefaultAsync(e => e.Id == id, ct);

    public Task<Evento?> GetTrackedByIdAsync(Guid id, CancellationToken ct = default) =>
        _db.Eventos.FirstOrDefaultAsync(e => e.Id == id, ct);

    public Task DeleteAsync(Evento evento, CancellationToken ct = default)
    {
        _db.Eventos.Remove(evento);
        return Task.CompletedTask;
    }

    public Task SaveChangesAsync(CancellationToken ct = default) => _db.SaveChangesAsync(ct);

    public async Task<(IReadOnlyList<Evento> Items, int Total)> SearchAsync(
        string? buscar,
        string? lugar,
        DateTime? desde,
        DateTime? hasta,
        string sortBy,
        string sortDir,
        int pagina,
        int tamanioPagina,
        CancellationToken ct)
    {
        var query = _db.Eventos.AsNoTracking().AsQueryable();

        if (!string.IsNullOrWhiteSpace(buscar))
        {
            var texto = buscar.Trim();
            query = query.Where(e =>
                e.NombreEvento.Contains(texto) ||
                (e.Descripcion != null && e.Descripcion.Contains(texto)) ||
                e.Lugar.Contains(texto));
        }

        if (!string.IsNullOrWhiteSpace(lugar))
            query = query.Where(e => e.Lugar.Contains(lugar.Trim()));

        if (desde.HasValue)
            query = query.Where(e => e.FechaHoraInicio >= desde.Value);

        if (hasta.HasValue)
            query = query.Where(e => e.FechaHoraInicio <= hasta.Value);

        var desc = string.Equals(sortDir, "desc", StringComparison.OrdinalIgnoreCase);
        query = (sortBy ?? "").ToLowerInvariant() switch
        {
            "nombreevento" => desc ? query.OrderByDescending(e => e.NombreEvento) : query.OrderBy(e => e.NombreEvento),
            "capacidad" => desc ? query.OrderByDescending(e => e.Capacidad) : query.OrderBy(e => e.Capacidad),
            "fechahorafinal" => desc ? query.OrderByDescending(e => e.FechaHoraFinal) : query.OrderBy(e => e.FechaHoraFinal),
            _ => desc ? query.OrderByDescending(e => e.FechaHoraInicio) : query.OrderBy(e => e.FechaHoraInicio)
        };

        var total = await query.CountAsync(ct);
        var items = await query
            .Skip((pagina - 1) * tamanioPagina)
            .Take(tamanioPagina)
            .ToListAsync(ct);

        return (items, total);
    }
}
