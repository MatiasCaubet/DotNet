namespace EventHub.Dominio.Excepciones;

public sealed class CapacidadMaxima : ExcepcionDeDominio
{
    public CapacidadMaxima(string message)
        : base(code: "CAPACIDAD_MAXIMA", message: message, httpStatus: 422)
    { }
}