using System.Net;
using System.Text.Json;
using top.carservices.Application.Common.Exceptions;

namespace top.carservices.API.Middleware;

public sealed class GlobalExceptionHandler
{
    private readonly RequestDelegate _next;
    private readonly ILogger<GlobalExceptionHandler> _logger;

    public GlobalExceptionHandler(RequestDelegate next, ILogger<GlobalExceptionHandler> logger)
    {
        _next = next;
        _logger = logger;
    }

    public async Task Invoke(HttpContext context)
    {
        try
        {
            await _next(context);
        }
        catch (ValidationException vex)
        {
            await HandleValidationException(context, vex);
        }
        catch (Exception ex)
        {
            await HandleGenericException(context, ex);
        }
    }

    private async Task HandleValidationException(HttpContext context, ValidationException vex)
    {
        _logger.LogWarning(vex, "Validation failure");
        
        context.Response.ContentType = "application/json";
        context.Response.StatusCode = (int)HttpStatusCode.BadRequest;

        var payload = new
        {
            error = "ValidationFailed",
            message = vex.Message,
            errors = vex.Errors
        };

        await context.Response.WriteAsync(JsonSerializer.Serialize(payload));
    }

    private async Task HandleGenericException(HttpContext context, Exception ex)
    {
        _logger.LogError(ex, "Unhandled exception");
        
        context.Response.ContentType = "application/json";
        context.Response.StatusCode = (int)HttpStatusCode.InternalServerError;

        var payload = new
        {
            error = "InternalServerError",
            message = "An unexpected error occurred."
        };

        await context.Response.WriteAsync(JsonSerializer.Serialize(payload));
    }
}
