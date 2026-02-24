using EventHub.Aplicacion.Interfaces.Services;
using EventHub.Dominio;
using Microsoft.AspNetCore.Identity;

namespace EventHub.Infraestructura;

public class HasheadorPassword : IHasheadorPassword 
{
    private readonly PasswordHasher<Usuario> _hasher = new();

    public string Hashear(Usuario usuario, string password)
        => _hasher.HashPassword(usuario, password);

    public bool Verificar(Usuario usuario, string password, string hash)
        => _hasher.VerifyHashedPassword(usuario, hash, password)
           == PasswordVerificationResult.Success;
}