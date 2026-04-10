using FluentValidation;
using System.Net;
using System.Text.Json;

namespace Presentation.Middlewares;

public class ExceptionMiddleware(RequestDelegate next)
{
    private readonly RequestDelegate _next = next;

    public async Task Invoke(HttpContext context)
    {
        try
        {
            await _next(context);
        }
        catch (ValidationException ex)
        {
            await HandleValidationException(context, ex);
        }
        catch (Exception ex)
        {
            await HandleGenericException(context, ex);
        }
    }

    private static async Task HandleValidationException(HttpContext context, ValidationException ex)
    {
        context.Response.StatusCode = (int)HttpStatusCode.BadRequest;
        context.Response.ContentType = "application/json";

        var errors = ex.Errors
            .Select(e => e.ErrorMessage)
            .ToList();

        var result = JsonSerializer.Serialize(new
        {
            errors
        });

        await context.Response.WriteAsync(result);
    }

    private static async Task HandleGenericException(HttpContext context, Exception ex)
    {
        context.Response.StatusCode = (int)HttpStatusCode.InternalServerError;
        context.Response.ContentType = "application/json";

        var result = JsonSerializer.Serialize(new
        {
            error = "Error interno del servidor"
        });

        await context.Response.WriteAsync(result);
    }
}