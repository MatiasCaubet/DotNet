# EventHub API

[Guía de instalación y pruebas](../README.md) · [English](../README.md#english)

I implemented the reservation flow across the domain, application, infrastructure and API layers. The HTTP tests verify access to the catalog and protected routes.


API REST desarrollada con ASP.NET Core (.NET 8) para la gestión de eventos y tickets, con autenticación JWT y estructura por capas.

El proyecto fue organizado para mantener una arquitectura limpia y consistente, separando responsabilidades en Dominio, Aplicación, Infraestructura y API, con todas las capas dentro de `src/`.

## Tecnologías

- NET 8
- ASP.NET Core Web API
- Entity Framework Core
- PostgreSQL (Npgsql)
- JWT Bearer Authentication
- Serilog
- Swagger / OpenAPI
- Postman (colección incluida)

## Funcionalidades principales

### Auth

- Registro de usuario
- Login con JWT
- Endpoint para obtener datos del usuario autenticado (`/api/auth/me`)

### Eventos

- Crear evento (solo Admin)
- Listar eventos
- Obtener evento por ID
- Actualizar evento (solo Admin)
- Eliminar evento (solo Admin)

### Tickets

- Comprar ticket para un evento (usuario autenticado)
- Ver tickets del usuario autenticado

## Estructura del proyecto

```jsx

EventHub/
├─ src/
│  ├─ EventHub.Api/
│  ├─ EventHub.Aplicacion/
│  ├─ EventHub.Dominio/
│  └─ EventHub.Infraestructura/
├─ test/                         (opcional / en evolución)
├─ EventHub.sln
├─ README.md
└─ .gitignore
```

### Estructura de `EventHub.Aplicacion`

```
EventHub.Aplicacion/
├─ DTOs/
│  ├─ Auth/
│  ├─ Eventos/
│  └─ Tickets/
├─ Interfaces/
│  ├─ Repositories/
│  └─ Services/
├─ Services/
│  ├─ AuthService.cs
│  ├─ EventoService.cs
│  └─ TicketService.cs
└─ Exceptions/
```

## Arquitectura por capas

### `EventHub.Dominio`

Contiene las entidades y reglas centrales del dominio:

- `Usuario`
- `Evento`
- `Ticket`
- enums / tipos de apoyo

### `EventHub.Aplicacion`

Contiene la lógica de aplicación:

- DTOs
- interfaces de repositorios y servicios
- services de negocio (casos de uso)
- excepciones de aplicación

### `EventHub.Infraestructura`

Contiene implementaciones técnicas:

- `DbContext`
- repositorios EF Core
- servicios técnicos (JWT, hashing, etc.)
- configuraciones de persistencia

### `EventHub.Api`

Capa de entrada:

- controllers
- configuración de DI
- JWT / Swagger
- manejo global de errores
- seeding inicial

---

## Requisitos previos

- .NET 8 SDK
- PostgreSQL disponible (local o Docker)
- (Opcional) pgAdmin para inspeccionar la base
- Postman para probar endpoints

---

## Configuración de base de datos

El proyecto usa PostgreSQL mediante `Npgsql`.

### `appsettings.Development.json` (ejemplo)

```
{
  "ConnectionStrings": {
    "EventHubDb": "Host=localhost;Port=5532;Database=lab;Username=matiasec;Password=admin"
  },
  "SeedAdmin": {
    "Email":"admin@eventhub.local",
    "Password":"admin",
    "NombreUsuario":"matiasec"
  }
}
```

> Ajustar `Host`, `Port`, `Database`, `Username` y `Password` según tu instancia local de PostgreSQL.
> 

---

## Seed de Admin

Al iniciar la aplicación, se ejecuta automáticamente un seeding que crea un usuario administrador (si no existe) usando la configuración de `SeedAdmin`.

Esto permite empezar a probar endpoints protegidos sin crear un admin manualmente.

### Credenciales de ejemplo del admin seed

- **Email:** `admin@eventhub.local`
- **Password:** `admin`

## Cómo ejecutar el proyecto

Para una instalación nueva seguí primero la [guía con migraciones](../README.md). Estos pasos suponen que ya configuraste la base de desarrollo.

### 1) Clonar el repositorio

```
git clone https://github.com/MatiasCaubet/DotNet.git
cd DotNet/EventHub
```

### 2) Restaurar paquetes

```
dotnet restore
```

### 3) Ejecutar la API

```
cd src/EventHub.Api
dotnet run
```

### 4) Abrir Swagger

Al iniciar, la API queda disponible en el puerto configurado (por ejemplo `5062`).

Swagger:

```
http://localhost:5062/swagger
```

## Autenticación (JWT)

Los endpoints protegidos requieren token Bearer.

Flujo recomendado:

1. `POST /api/auth/register` (opcional para usuario normal)
2. `POST /api/auth/login`
3. Copiar token JWT
4. Enviar header:
    - `Authorization: Bearer <token>`

---

## Endpoints principales

### Auth

- `POST /api/auth/register`
- `POST /api/auth/login`
- `GET /api/auth/me` 🔒

### Eventos

- `POST /api/eventos` 🔒 (Admin)
- `GET /api/eventos`
- `GET /api/eventos/{id}`
- `PUT /api/eventos/{id}` 🔒 (Admin)
- `DELETE /api/eventos/{id}` 🔒 (Admin)

### Tickets

- `POST /api/eventos/{eventoId}/tickets` 🔒
- `GET /api/usuarios/me/tickets` 🔒

## Pruebas con Swagger

El proyecto incluye Swagger habilitado para explorar y probar endpoints.

Para endpoints protegidos:

1. Hacer login
2. Copiar el `token` de la respuesta
3. Click en **Authorize**
4. Pegar:
    
    ```
    Bearer TU_TOKEN
    ```
    

## Colección de Postman

El proyecto puede probarse con Postman usando la colección incluida.

### Variables usadas en la colección

- `baseUrl`
- `token`
- `adminToken`
- `eventId`
- `adminEmail`
- `adminPassword`
- `userEmail`
- `userPassword`
- `userNombre`

### Flujo sugerido en Postman

1. **Login admin (seed)** → guarda `adminToken`
2. **Crear evento (Admin)** → guarda `eventId`
3. **Register user**
4. **Login user** → guarda `token`
5. **Comprar ticket**
6. **Mis tickets**

> Antes de subir la colección a GitHub, se recomienda limpiar variables sensibles (`token`, `adminToken`, `eventId`).
> 

## Ejemplo de request (crear evento)

```
{
  "nombreEvento":"Recital de ejemplo",
  "descripcion":"Evento de prueba creado desde Postman",
  "lugar":"La Plata",
  "fechaHoraInicio":"2026-03-01T21:00:00Z",
  "fechaHoraFinal":"2026-03-01T23:00:00Z",
  "capacidad":100
}
```

## Buenas prácticas aplicadas

- Separación por capas (`Dominio`, `Aplicacion`, `Infraestructura`, `Api`)
- DTOs para entrada/salida
- Interfaces para desacoplar repositorios y servicios
- Services de aplicación con lógica de negocio
- Autenticación JWT
- Seeding de admin configurable
- Swagger para documentación y pruebas rápidas
- Estructura preparada para testeo y crecimiento

## Docker y pruebas de integración

La [guía de la raíz](../README.md) explica cómo iniciar PostgreSQL con Compose, aplicar las migraciones y ejecutar las pruebas HTTP sin crear un administrador.

## Autor

**Matías Caubet**
