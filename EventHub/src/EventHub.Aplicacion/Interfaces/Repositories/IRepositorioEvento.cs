using EventHub.Aplicacion.DTOs.Eventos;
using EventHub.Dominio;

namespace EventHub.Aplicacion.Interfaces.Repositories;

public interface IRepositorioEvento
{
    Task AddAsync(Evento evento, CancellationToken ct = default);
    Task<Evento?> GetByIdAsync(Guid id, CancellationToken ct = default);
    Task<Evento?> GetTrackedByIdAsync(Guid id, CancellationToken ct = default);
    Task DeleteAsync(Evento evento, CancellationToken ct = default);
    Task SaveChangesAsync(CancellationToken ct = default);
    Task<(IReadOnlyList<Evento> Items, int Total)> SearchAsync(
        string? buscar,
        string? lugar,
        DateTime? desde,
        DateTime? hasta,
        string sortBy,
        string sortDir,
        int pagina,
        int tamanioPagina,
        CancellationToken ct);
}
