using EventHub.Dominio;
using FluentAssertions;

public class TicketTests
{
    [Fact]
    public void Crear_ticket_valido_queda_reservado()
    {
        var t = new Ticket(Guid.NewGuid(), Guid.NewGuid());

        t.Status.Should().Be(TicketStatus.Reservado);
    }

    [Fact]
    public void Crear_ticket_con_evento_vacio_tira_Error()
    {
        Action act = () => new Ticket(Guid.Empty, Guid.NewGuid());
        act.Should().Throw<ArgumentException>();
    }
}