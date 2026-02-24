using EventHub.Aplicacion.Services;
using EventHub.Aplicacion.Interfaces.Repositories;
using EventHub.Aplicacion.DTOs.Eventos;
using EventHub.Dominio;
using FluentAssertions;
using Moq;
using Microsoft.Extensions.Logging;

public class EventoServiceTests
{
    [Fact]
    public async Task CrearAsync_guarda_y_devuelve_evento()
    {
        var repo = new Mock<IRepositorioEvento>();

        var logger = new Mock<ILogger<EventoService>>();

        var service = new EventoService(repo.Object, logger.Object);

        var req = new EventoCreateRequest
        {
            NombreEvento = "A",
            Lugar = "B",
            FechaHoraInicio = DateTime.UtcNow.AddDays(1),
            FechaHoraFinal = DateTime.UtcNow.AddDays(1).AddHours(1),
            Capacidad = 10
        };

        var creadorId = Guid.NewGuid();

        var ev = await service.CrearAsync(req, creadorId, CancellationToken.None);

        repo.Verify(r => r.AddAsync(It.IsAny<Evento>(), It.IsAny<CancellationToken>()), Times.Once);
        repo.Verify(r => r.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
        ev.CreadoPorId.Should().Be(creadorId);
    }

    [Fact]
    public async Task ActualizarAsync_actualiza_y_persiste()
    {
        var repo = new Mock<IRepositorioEvento>();
        var logger = new Mock<ILogger<EventoService>>();
        var service = new EventoService(repo.Object, logger.Object);

        var creadorId = Guid.NewGuid();
        var evento = new Evento(
            "Nombre viejo",
            "Desc vieja",
            "Lugar viejo",
            DateTime.UtcNow.AddDays(5),
            DateTime.UtcNow.AddDays(5).AddHours(2),
            50,
            creadorId
        );

        var req = new EventoUpdateRequest
        {
            NombreEvento = "Nombre nuevo",
            Descripcion = "Desc nueva",
            Lugar = "Lugar nuevo",
            FechaHoraInicio = DateTime.UtcNow.AddDays(10),
            FechaHoraFinal = DateTime.UtcNow.AddDays(10).AddHours(3),
            Capacidad = 120
        };

        repo.Setup(r => r.GetTrackedByIdAsync(evento.Id, It.IsAny<CancellationToken>()))
            .ReturnsAsync(evento);
        repo.Setup(r => r.SaveChangesAsync(It.IsAny<CancellationToken>()))
            .Returns(Task.CompletedTask);

    
        var updated = await service.ActualizarAsync(evento.Id, req, CancellationToken.None);

      
        Assert.Equal(req.NombreEvento, updated.NombreEvento);
        Assert.Equal(req.Descripcion, updated.Descripcion);
        Assert.Equal(req.Lugar, updated.Lugar);
        Assert.Equal(req.FechaHoraInicio, updated.FechaHoraInicio);
        Assert.Equal(req.FechaHoraFinal, updated.FechaHoraFinal);
        Assert.Equal(req.Capacidad, updated.Capacidad);

        repo.Verify(r => r.GetTrackedByIdAsync(evento.Id, It.IsAny<CancellationToken>()), Times.Once);
        repo.Verify(r => r.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task EliminarAsync_elimina_y_persiste()
    {
        
        var repo = new Mock<IRepositorioEvento>();
        var logger = new Mock<ILogger<EventoService>>();
        var service = new EventoService(repo.Object, logger.Object);

        var creadorId = Guid.NewGuid();
        var evento = new Evento(
            "Evento",
            "Desc",
            "Lugar",
            DateTime.UtcNow.AddDays(2),
            DateTime.UtcNow.AddDays(2).AddHours(1),
            10,
            creadorId
        );

        repo.Setup(r => r.GetTrackedByIdAsync(evento.Id, It.IsAny<CancellationToken>()))
            .ReturnsAsync(evento);

        repo.Setup(r => r.DeleteAsync(evento, It.IsAny<CancellationToken>()))
            .Returns(Task.CompletedTask);

        repo.Setup(r => r.SaveChangesAsync(It.IsAny<CancellationToken>()))
            .Returns(Task.CompletedTask);

        
        await service.EliminarAsync(evento.Id, CancellationToken.None);

    
        repo.Verify(r => r.GetTrackedByIdAsync(evento.Id, It.IsAny<CancellationToken>()), Times.Once);
        repo.Verify(r => r.DeleteAsync(evento, It.IsAny<CancellationToken>()), Times.Once);
        repo.Verify(r => r.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
    }

}
