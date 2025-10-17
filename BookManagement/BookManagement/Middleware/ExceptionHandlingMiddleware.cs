using FluentValidation;
using System.Text.Json;

namespace BookManagement.Middleware;

public class ExceptionHandlingMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<ExceptionHandlingMiddleware> _logger;

    public ExceptionHandlingMiddleware(RequestDelegate next, ILogger<ExceptionHandlingMiddleware> logger)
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
            _logger.LogError(ex, "An unhandled exception occurred at {Path}", context.Request.Path);
            await HandleExceptionAsync(context, ex);
        }
    }

    private static async Task HandleExceptionAsync(HttpContext context, Exception exception)
    {
        context.Response.ContentType = "application/json";

        var response = exception switch
        {
            ArgumentNullException => new ErrorResponse("Required parameter is missing", 400),
            ArgumentException argEx => new ErrorResponse(argEx.Message, 400),
            KeyNotFoundException => new ErrorResponse("Resource not found", 404),
            UnauthorizedAccessException => new ErrorResponse("Unauthorized access", 401),
            ValidationException valEx => new ErrorResponse($"Validation failed: {valEx.Message}", 400),
            InvalidOperationException invOpEx => new ErrorResponse(invOpEx.Message, 400),
            NotSupportedException => new ErrorResponse("Operation not supported", 400),
            FormatException => new ErrorResponse("Invalid format provided", 400),
            _ => new ErrorResponse("An internal server error occurred", 500)
        };

        context.Response.StatusCode = response.StatusCode;
        
        var jsonResponse = JsonSerializer.Serialize(response, new JsonSerializerOptions
        {
            PropertyNamingPolicy = JsonNamingPolicy.CamelCase
        });
        
        await context.Response.WriteAsync(jsonResponse);
    }
}

public record ErrorResponse(string Message, int StatusCode);
