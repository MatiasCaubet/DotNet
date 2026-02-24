using EventHub.Dominio;

namespace EventHub.Aplicacion.Interfaces.Services;

public interface ITokenService
{
    string CrearToken(Usuario usuario);
}