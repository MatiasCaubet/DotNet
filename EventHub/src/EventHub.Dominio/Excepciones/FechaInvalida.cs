namespace EventHub.Dominio.Excepciones;

public sealed class FechaInvalida : ExcepcionDeDominio
{
    public FechaInvalida(string message)
        : base(code: "FECHA_INVALIDA", message: message, httpStatus: 422)
    { }
}