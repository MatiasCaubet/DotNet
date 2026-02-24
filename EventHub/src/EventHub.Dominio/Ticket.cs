namespace EventHub.Dominio;

public class Ticket
{
    public Guid Id { get; private set; }
    public Guid IdEvento { get; private set; }
    public Evento? Evento { get; private set; }
    public Guid IdUsuario { get; private set; }
    public Usuario? Usuario { get; private set; }
    public TicketStatus Status { get; private set; } = TicketStatus.Reservado;
    public DateTime FechaCreacion { get; private set; } = DateTime.UtcNow;

    private Ticket() { }

    public Ticket(Guid idEvento, Guid idUsuario)
    {
        this.Id = Guid.NewGuid();
        if (idEvento == Guid.Empty)
            throw new ArgumentException("IDEvento inválido");

        if (idUsuario == Guid.Empty)
            throw new ArgumentException("IDUsuario inválido");

        this.IdEvento = idEvento;
        this.IdUsuario = idUsuario;
    }
}
