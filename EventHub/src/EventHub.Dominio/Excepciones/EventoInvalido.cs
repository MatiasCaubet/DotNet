namespace EventHub.Dominio.Excepciones;

public sealed class EventoInvalido : ExcepcionDeDominio 
{
    public EventoInvalido(string message)
        : base(code: "EVENTO_INVALIDO", message: message, httpStatus: 400)
    { }
}