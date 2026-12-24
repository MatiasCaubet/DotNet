# EventHub

[![EventHub](https://github.com/MatiasCaubet/DotNet/actions/workflows/ci.yml/badge.svg?branch=main)](https://github.com/MatiasCaubet/DotNet/actions/workflows/ci.yml)
![.NET 8](https://img.shields.io/badge/.NET-8-51328c)
![PostgreSQL 16](https://img.shields.io/badge/PostgreSQL-16-315572)

[English](#english) · [Endpoints y Postman](EventHub/) · [Modelo de dominio](EventHub/UML%20EventHub.png) · [Pruebas](EventHub/test/)

En EventHub trabajé sobre una pregunta bastante concreta. ¿Qué puede hacer alguien que todavía no inició sesión y qué cambia cuando entra como usuario o como administrador?

El catálogo de eventos es público. Para reservar una entrada y consultar las propias hace falta identificarse. Crear un evento, modificarlo o eliminarlo queda a cargo del administrador.

## El recorrido de una reserva

```mermaid
sequenceDiagram
    actor U as Usuario
    participant A as API
    participant S as TicketService
    participant D as Dominio
    participant R as Repositorio
    U->>A: POST /api/eventos/{id}/tickets
    A->>A: Validar token e identificar al usuario
    A->>S: Solicitar reserva
    S->>D: Crear ticket
    D-->>S: Ticket reservado
    S->>R: Guardar en PostgreSQL
    R-->>S: Confirmación
    S-->>A: Resultado
    A-->>U: Respuesta HTTP
```

Separé las reglas del [dominio](EventHub/src/EventHub.Dominio/) de los [servicios de aplicación](EventHub/src/EventHub.Aplicacion/). Por ejemplo, puedo probar que un ticket nuevo queda reservado sin iniciar el servidor. Para comprobar que un usuario anónimo recibe un 401 sí hago una petición HTTP a la [API](EventHub/src/EventHub.Api/). Las migraciones y los repositorios están en [Infraestructura](EventHub/src/EventHub.Infraestructura/).

## Probarlo en local

Necesitás el SDK de .NET 8, Docker Compose, Bash y OpenSSL. Los comandos generan credenciales para una base local nueva. Usá la misma terminal durante el arranque.

```bash
git clone https://github.com/MatiasCaubet/DotNet.git
cd DotNet
export EVENTHUB_DB_PASSWORD="$(openssl rand -hex 24)"
export ConnectionStrings__EventHubDb="Host=127.0.0.1;Database=eventhub;Username=eventhub;Password=$EVENTHUB_DB_PASSWORD"
export Jwt__Key="$(openssl rand -hex 48)"
export Jwt__Issuer=EventHubLocal Jwt__Audience=EventHubLocal
export ASPNETCORE_ENVIRONMENT=Production ASPNETCORE_URLS=http://127.0.0.1:5062
docker compose up -d --wait
dotnet tool install dotnet-ef --tool-path ./.tools --version '8.*'
./.tools/dotnet-ef database update -p EventHub/src/EventHub.Infraestructura -s EventHub/src/EventHub.Api -c EventHubDbContext
dotnet run --no-launch-profile --project EventHub/src/EventHub.Api
```

En otra terminal, desde la raíz de DotNet, podés comprobar la conexión a PostgreSQL, consultar el catálogo y probar una ruta protegida.

```bash
curl -i http://127.0.0.1:5062/health/ready
curl -i http://127.0.0.1:5062/api/eventos
curl -i http://127.0.0.1:5062/api/usuarios/me/tickets
```

Las dos primeras consultas deberían devolver 200 y la última 401. Para habilitar Swagger y el administrador de desarrollo, revisá la [configuración del proyecto](EventHub/). El arranque de arriba evita crear ese administrador.

## Pruebas y cobertura

```bash
dotnet test EventHub/test/EventHub.UnitTests --collect:"XPlat Code Coverage"
EVENTHUB_URL=http://127.0.0.1:5062 dotnet test EventHub/test/EventHub.IntegrationTests
```

Sin `EVENTHUB_URL` se omiten las pruebas HTTP. [El flujo de integración](.github/workflows/ci.yml) compila con analizadores de .NET, aplica las migraciones en PostgreSQL y ejecuta ambas suites. Publica el informe de cobertura de las pruebas unitarias y los resultados HTTP en formato TRX.

Detené el servidor con Ctrl+C y ejecutá `docker compose down` en la primera terminal. El volumen conserva los datos. Si querés reutilizarlos, guardá la contraseña local en un gestor de secretos y usá la misma al volver a iniciar. La instalación de dotnet-ef se hace una sola vez.

## English

I built a ticket reservation API with ASP.NET Core 8, EF Core and PostgreSQL. Visitors can browse events, signed-in users can reserve and list their own tickets, and administrators manage the catalog. JWT authentication runs at the API boundary. Ticket creation rules live in the domain so I can test them independently of HTTP and the database.

Run the first Bash block with the .NET 8 SDK, Docker Compose and OpenSSL. It starts PostgreSQL, applies migrations and launches the API on loopback without a seeded administrator. In a second terminal, run the three requests and the test commands from the repository root. Expect 200, 200 and 401. The HTTP tests require `EVENTHUB_URL`. Actions publishes unit coverage and HTTP test results.

Stop the API with Ctrl+C and run `docker compose down` in the original shell. The database volume persists, so save the generated database password securely before closing that shell if you plan to reuse it.
