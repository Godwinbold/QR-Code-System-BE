using FluentValidation;
using System.Text.Json;
using QrSystem.Application.DTOs;

namespace QrSystem.API.Middleware;

public class ValidationMiddleware
{
    private readonly RequestDelegate _next;

    public ValidationMiddleware(RequestDelegate next) => _next = next;

    public async Task InvokeAsync(HttpContext context)
    {
        await _next(context);
    }
}

/// <summary>
/// Filter that catches FluentValidation exceptions and returns structured 400 responses.
/// </summary>
public class ValidationFilter : IEndpointFilter
{
    public async ValueTask<object?> InvokeAsync(EndpointFilterInvocationContext ctx, EndpointFilterDelegate next)
    {
        try
        {
            return await next(ctx);
        }
        catch (ValidationException ex)
        {
            var errors = ex.Errors.Select(e => new { field = e.PropertyName, message = e.ErrorMessage });
            return Results.BadRequest(new { success = false, message = "Validation failed.", errors });
        }
    }
}
