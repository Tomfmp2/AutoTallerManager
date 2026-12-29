using FluentValidation;
using Microsoft.AspNetCore.Diagnostics;
using Microsoft.EntityFrameworkCore;
using Npgsql;

namespace Api.Errors;

/// <summary>Convierte las excepciones en respuestas con el mismo formato y sin detalles internos.</summary>
public class ApiExceptionHandler(ILogger<ApiExceptionHandler> logger) : IExceptionHandler
{
    public async ValueTask<bool> TryHandleAsync(HttpContext http, Exception exception, CancellationToken cancellationToken)
    {
        var (status, message) = exception switch
        {
            ValidationException validation => (StatusCodes.Status400BadRequest,
                string.Join(" ", validation.Errors.Select(e => e.ErrorMessage).Distinct())),
            BadHttpRequestException => (StatusCodes.Status400BadRequest, "La petición no es válida."),
            DbUpdateConcurrencyException => (StatusCodes.Status409Conflict,
                "Otra persona cambió estos datos mientras los veías. Actualiza la página y vuelve a intentarlo."),
            DbUpdateException { InnerException: PostgresException { SqlState: PostgresErrorCodes.UniqueViolation } } =>
                (StatusCodes.Status409Conflict, "Ya existe un registro con esos datos."),
            _ => (StatusCodes.Status500InternalServerError, "Algo falló en el servidor. Inténtalo de nuevo en un momento.")
        };

        if (status == StatusCodes.Status500InternalServerError)
            logger.LogError(exception, "Error sin controlar en {Method} {Path}", http.Request.Method, http.Request.Path);

        http.Response.StatusCode = status;
        await http.Response.WriteAsJsonAsync(new ApiError(message), cancellationToken);
        return true;
    }
}
