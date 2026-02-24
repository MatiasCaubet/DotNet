namespace EventHub.Dominio.Excepciones;

public sealed class CapacidadAgotada : ExcepcionDeDominio
{
    public CapacidadAgotada(Guid eventoId)
        : base("CAPACIDAD_AGOTADA",
               $"No hay cupos disponibles para el evento {eventoId}.",
               409)
    { }
}