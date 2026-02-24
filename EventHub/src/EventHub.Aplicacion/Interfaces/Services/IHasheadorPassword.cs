using EventHub.Dominio;

namespace EventHub.Aplicacion.Interfaces.Services;

public interface IHasheadorPassword 
{
    string Hashear(Usuario usuario, string password);
    bool Verificar(Usuario usuario, string password, string hash);
}