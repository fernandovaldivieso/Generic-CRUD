using System.Net;
using System.Text.Json;
using Generic_Crud.Entities.Common;
using Microsoft.EntityFrameworkCore;

namespace Generic_Crud.API.Middleware;

public class ExceptionMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<ExceptionMiddleware> _logger;

    public ExceptionMiddleware(RequestDelegate next, ILogger<ExceptionMiddleware> logger)
    {
        _next = next;
        _logger = logger;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        try
        {
            await _next(context);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error no controlado: {Message}", ex.Message);
            await HandleExceptionAsync(context, ex);
        }
    }

    private static async Task HandleExceptionAsync(HttpContext context, Exception exception)
    {
        context.Response.ContentType = "application/json";

        var response = exception switch
        {
            DbUpdateConcurrencyException => ApiResponse.InternalError(
                "Conflicto de concurrencia: el registro fue modificado por otro usuario.",
                new List<string> { exception.Message }),

            DbUpdateException dbEx => ApiResponse.InternalError(
                "Error al guardar en la base de datos.",
                new List<string> { dbEx.InnerException?.Message ?? dbEx.Message }),

            ArgumentException argEx => ApiResponse.BadRequest(argEx.Message),

            KeyNotFoundException knfEx => ApiResponse.NotFound(knfEx.Message),

            InvalidOperationException ioEx => ApiResponse.InternalError(
                "Error interno de operación.",
                new List<string> { ioEx.Message }),

            _ => ApiResponse.InternalError(
                "Ha ocurrido un error interno en el servidor.",
                new List<string> { exception.Message })
        };

        // Ajustar status code según el tipo
        response.StatusCode = exception switch
        {
            DbUpdateConcurrencyException => 409,
            ArgumentException => 400,
            KeyNotFoundException => 404,
            _ => 500
        };

        context.Response.StatusCode = response.StatusCode;

        var json = JsonSerializer.Serialize(response, new JsonSerializerOptions
        {
            PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
            DefaultIgnoreCondition = System.Text.Json.Serialization.JsonIgnoreCondition.WhenWritingNull
        });

        await context.Response.WriteAsync(json);
    }
}
