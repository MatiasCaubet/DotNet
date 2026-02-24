using EventHub.Aplicacion.DTOs.Eventos;
using Microsoft.OpenApi.Any;
using Microsoft.OpenApi.Models;
using Swashbuckle.AspNetCore.SwaggerGen;

namespace EventHub.Api.Swagger;

public sealed class EventoCreateRequestSchemaFilter : ISchemaFilter
{
    public void Apply(OpenApiSchema schema, SchemaFilterContext context)
    {
        if (context.Type != typeof(EventoCreateRequest))
            return;

        var inicio = DateTime.UtcNow.AddDays(1);
        var fin = inicio.AddHours(2);

        schema.Example = new OpenApiObject
        {
            ["nombreEvento"] = new OpenApiString("Recital de ejemplo"),
            ["descripcion"] = new OpenApiString("Evento de ejemplo para Swagger"),
            ["lugar"] = new OpenApiString("Buenos Aires"),
            ["fechaHoraInicio"] = new OpenApiString(inicio.ToString("O")),
            ["fechaHoraFinal"] = new OpenApiString(fin.ToString("O")),
            ["capacidad"] = new OpenApiInteger(100)
        };
    }
}
