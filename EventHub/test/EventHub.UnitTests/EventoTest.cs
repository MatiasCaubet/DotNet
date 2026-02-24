using EventHub.Dominio;
using EventHub.Dominio.Excepciones;
using FluentAssertions;

public class EventoTests
{
    [Fact]
    public void Crear_evento_valido_ok()
    {
        var creadorId = Guid.NewGuid();
        var inicio = DateTime.UtcNow.AddDays(1);
        var fin = inicio.AddHours(2);

        var e = new Evento("Recital", "Desc", "La Plata", inicio, fin, 100, creadorId);

        e.NombreEvento.Should().Be("Recital");
        e.Capacidad.Should().Be(100);
        e.CreadoPorId.Should().Be(creadorId);
    }

    [Fact]
    public void Actualizar_capacidad_invalida_tira_excepcion()
    {
        var creadorId = Guid.NewGuid();
        var inicio = DateTime.UtcNow.AddDays(1);
        var fin = inicio.AddHours(2);

        var e = new Evento("A", null, "B", inicio, fin, 10, creadorId);

        Action act = () => e.Actualizar("A", null, "B", inicio, fin, 0);

        act.Should().Throw<CapacidadMaxima>();
    }

    [Fact]
    public void Actualizar_fechas_invalidas_tira_excepcion()
    {
        var creadorId = Guid.NewGuid();
        var inicio = DateTime.UtcNow.AddDays(1);

        var e = new Evento("A", null, "B", inicio, inicio.AddHours(1), 10, creadorId);

        Action act = () => e.Actualizar("A", null, "B", inicio, inicio, 10);

        act.Should().Throw<FechaInvalida>();
    }
}