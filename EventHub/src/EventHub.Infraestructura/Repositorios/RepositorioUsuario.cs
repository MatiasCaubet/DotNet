using EventHub.Aplicacion.Interfaces.Repositories;
using EventHub.Dominio;
using Microsoft.EntityFrameworkCore;

namespace EventHub.Infraestructura.Repositorios;

public class RepositorioUsuario : IRepositorioUsuario
{
    private readonly EventHubDbContext _db;

    public RepositorioUsuario(EventHubDbContext db)
    {
        _db = db;
    }

    public Task<Usuario?> GetByEmailAsync(string email, CancellationToken ct) =>
        _db.Usuarios.FirstOrDefaultAsync(u => u.Email == email, ct);

    public Task<Usuario?> GetByIdAsync(Guid id, CancellationToken ct) =>
        _db.Usuarios.FirstOrDefaultAsync(u => u.Id == id, ct);

    public Task AddAsync(Usuario usuario, CancellationToken ct) => _db.Usuarios.AddAsync(usuario, ct).AsTask();

    public Task SaveChangesAsync(CancellationToken ct) => _db.SaveChangesAsync(ct);
}
