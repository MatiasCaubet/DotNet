using EventHub.Aplicacion.DTOs.Auth;
using EventHub.Aplicacion.Interfaces.Repositories;
using EventHub.Aplicacion.Interfaces.Services;
using EventHub.Dominio;

namespace EventHub.Aplicacion.Services;

public class AuthService
{
    private readonly IRepositorioUsuario _repo;
    private readonly IHasheadorPassword _hasheador;
    private readonly ITokenService _tokens;

    public AuthService(IRepositorioUsuario repo, IHasheadorPassword hasheador, ITokenService tokens)
    {
        _repo = repo;
        _hasheador = hasheador;
        _tokens = tokens;
    }

    public async Task<AuthResponse> RegisterAsync(RegisterRequest req, CancellationToken ct)
    {
        var existing = await _repo.GetByEmailAsync(req.Email, ct);
        if (existing is not null)
            throw new InvalidOperationException("El email ya está registrado.");

        var usuario = new Usuario(req.NombreUsuario, req.Email, string.Empty, "User");
        usuario.PasswordHash = _hasheador.Hashear(usuario, req.Password);

        await _repo.AddAsync(usuario, ct);
        await _repo.SaveChangesAsync(ct);

        return CrearRespuesta(usuario);
    }

    public async Task<AuthResponse> LoginAsync(LoginRequest req, CancellationToken ct)
    {
        var usuario = await _repo.GetByEmailAsync(req.Email, ct);
        if (usuario is null)
            throw new UnauthorizedAccessException("Credenciales inválidas.");

        var ok = _hasheador.Verificar(usuario, req.Password, usuario.PasswordHash);
        if (!ok)
            throw new UnauthorizedAccessException("Credenciales inválidas.");

        return CrearRespuesta(usuario);
    }

    public async Task<MeResponse> MeAsync(Guid userId, CancellationToken ct)
    {
        var usuario = await _repo.GetByIdAsync(userId, ct);
        if (usuario is null)
            throw new KeyNotFoundException($"Usuario {userId} no encontrado");

        return new MeResponse
        {
            UserId = usuario.Id,
            Email = usuario.Email,
            Rol = usuario.Rol
        };
    }

    private AuthResponse CrearRespuesta(Usuario usuario)
    {
        var token = _tokens.CrearToken(usuario);

        return new AuthResponse
        {
            UserId = usuario.Id,
            Email = usuario.Email,
            Rol = usuario.Rol,
            Token = token
        };
    }
}
