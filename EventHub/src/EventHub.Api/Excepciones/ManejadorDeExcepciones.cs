using EventHub.Dominio.Excepciones;
using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;

namespace EventHub.Api.Excepciones;

public sealed class ManejadorDeExcepciones : IExceptionHandler
{
    private readonly ILogger<ManejadorDeExcepciones> _logger;

    public ManejadorDeExcepciones(ILogger<ManejadorDeExcepciones> logger)
    {
        _logger = logger;
    }

    public async ValueTask<bool> TryHandleAsync(HttpContext httpContext, Exception exception, CancellationToken ct)
    {
        var (status, title, type, detail) = exception switch
        {
            ExcepcionDeDominio ex => (ex.HttpStatus, ex.Code, $"https://httpstatuses.com/{ex.HttpStatus}", ex.Message),
            UnauthorizedAccessException => (StatusCodes.Status401Unauthorized, "UNAUTHORIZED", "https://httpstatuses.com/401", exception.Message),
            KeyNotFoundException => (StatusCodes.Status404NotFound, "NOT_FOUND", "https://httpstatuses.com/404", exception.Message),
            InvalidOperationException => (StatusCodes.Status409Conflict, "INVALID_OPERATION", "https://httpstatuses.com/409", exception.Message),
            ArgumentException => (StatusCodes.Status400BadRequest, "BAD_REQUEST", "https://httpstatuses.com/400", exception.Message),
            _ => (StatusCodes.Status500InternalServerError, "UNEXPECTED_ERROR", "https://httpstatuses.com/500", "Ocurrió un error inesperado.")
        };

        var method = httpContext.Request.Method;
        var path = httpContext.Request.Path.Value;
        var traceId = httpContext.TraceIdentifier;

        var problem = new ProblemDetails
        {
            Status = status,
            Title = title,
            Type = type,
            Detail = detail
        };

        problem.Extensions["traceId"] = traceId;

        if (status >= 500)
            _logger.LogError(exception, "Error en {Method} {Path} TraceId={TraceId}", method, path, traceId);
        else
            _logger.LogWarning(exception, "Error en {Method} {Path} TraceId={TraceId}", method, path, traceId);

        httpContext.Response.StatusCode = status;
        await httpContext.Response.WriteAsJsonAsync(problem, ct);
        return true;
    }
}
