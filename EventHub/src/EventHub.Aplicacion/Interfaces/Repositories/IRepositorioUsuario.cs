using EventHub.Dominio;

namespace EventHub.Aplicacion.Interfaces.Repositories;

public interface IRepositorioUsuario
{
    Task<Usuario?> GetByEmailAsync(string email, CancellationToken ct);
    Task<Usuario?> GetByIdAsync(Guid id, CancellationToken ct);
    Task AddAsync(Usuario usuario, CancellationToken ct);
    Task SaveChangesAsync(CancellationToken ct);
}