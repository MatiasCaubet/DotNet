using EventHub.Dominio.Excepciones;

namespace EventHub.Dominio;

public class Evento
{
    public Guid Id { get; private set; } = Guid.NewGuid();
    public string NombreEvento { get; private set; } = string.Empty;
    public string? Descripcion { get; private set; }
    public string Lugar { get; private set; } = string.Empty;
    public DateTime FechaHoraInicio { get; private set; }
    public DateTime FechaHoraFinal { get; private set; }
    public int Capacidad { get; private set; }
    public Guid CreadoPorId { get; private set; }
    public Usuario? CreadoPorUsuario { get; private set; }
    public ICollection<Ticket> Tickets { get; private set; } = new List<Ticket>();

    private Evento() { }

    public Evento(
        string nombreEvento,
        string? descripcion,
        string lugar,
        DateTime fechaHoraInicio,
        DateTime fechaHoraFinal,
        int capacidad,
        Guid creadoPorId)
    {
        this.CreadoPorId = creadoPorId;
        Actualizar(nombreEvento, descripcion, lugar, fechaHoraInicio, fechaHoraFinal, capacidad);
    }

    public void Actualizar(
        string nombreEvento,
        string? descripcion,
        string lugar,
        DateTime fechaHoraInicio,
        DateTime fechaHoraFinal,
        int capacidad)
    {
        if (string.IsNullOrWhiteSpace(nombreEvento))
            throw new EventoInvalido("NombreEvento requerido");

        if (string.IsNullOrWhiteSpace(lugar))
            throw new EventoInvalido("Lugar requerido");

        if (capacidad <= 0 || capacidad > 1_000_000)
            throw new CapacidadMaxima("Capacidad debe ser mayor a 0 y menor a 1.000.000");

        if (fechaHoraFinal <= fechaHoraInicio)
            throw new FechaInvalida("FechaHoraFinal debe ser mayor a FechaHoraInicio");

        NombreEvento = nombreEvento;
        Descripcion = descripcion;
        Lugar = lugar;
        FechaHoraInicio = fechaHoraInicio;
        FechaHoraFinal = fechaHoraFinal;
        Capacidad = capacidad;
    }
}
