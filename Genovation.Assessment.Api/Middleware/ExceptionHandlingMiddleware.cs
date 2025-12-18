using System.Net;
using System.Text.Json;
using Genovation.Assessment.Api.Exceptions;
using Genovation.Assessment.Api.Models;

namespace Genovation.Assessment.Api.Middleware;

/// <summary>
/// Global exception handling middleware for consistent error responses
/// </summary>
public class ExceptionHandlingMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<ExceptionHandlingMiddleware> _logger;
    private readonly IHostEnvironment _environment;

    public ExceptionHandlingMiddleware(
        RequestDelegate next, 
        ILogger<ExceptionHandlingMiddleware> logger,
        IHostEnvironment environment)
    {
        _next = next;
        _logger = logger;
        _environment = environment;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        try
        {
            await _next(context);
        }
        catch (Exception ex)
        {
            await HandleExceptionAsync(context, ex);
        }
    }

    private async Task HandleExceptionAsync(HttpContext context, Exception exception)
    {
        var (statusCode, response) = exception switch
        {
            ApiException apiEx => HandleApiException(apiEx),
            UnauthorizedAccessException => HandleUnauthorized(),
            ArgumentNullException argEx => HandleArgumentNull(argEx),
            ArgumentException argEx => HandleArgumentException(argEx),
            InvalidOperationException invEx => HandleInvalidOperation(invEx),
            _ => HandleUnknownException(exception)
        };

        // Log the exception
        LogException(exception, statusCode);

        // Write response
        context.Response.ContentType = "application/json";
        context.Response.StatusCode = statusCode;

        var jsonOptions = new JsonSerializerOptions
        {
            PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
            DefaultIgnoreCondition = System.Text.Json.Serialization.JsonIgnoreCondition.WhenWritingNull
        };

        await context.Response.WriteAsync(JsonSerializer.Serialize(response, jsonOptions));
    }

    private (int StatusCode, ApiResponse Response) HandleApiException(ApiException ex)
    {
        var response = ex is BadRequestException badRequest && badRequest.ValidationErrors != null
            ? ApiResponse.ErrorResponse(ex.Message, ex.ErrorCode, badRequest.ValidationErrors)
            : ApiResponse.ErrorResponse(ex.Message, ex.ErrorCode);

        return (ex.StatusCode, response);
    }

    private (int StatusCode, ApiResponse Response) HandleUnauthorized()
    {
        return (401, ApiResponse.ErrorResponse("Unauthorized access", "UNAUTHORIZED"));
    }

    private (int StatusCode, ApiResponse Response) HandleArgumentNull(ArgumentNullException ex)
    {
        return (400, ApiResponse.ErrorResponse($"Required parameter '{ex.ParamName}' is missing", "BAD_REQUEST"));
    }

    private (int StatusCode, ApiResponse Response) HandleArgumentException(ArgumentException ex)
    {
        return (400, ApiResponse.ErrorResponse(ex.Message, "BAD_REQUEST"));
    }

    private (int StatusCode, ApiResponse Response) HandleInvalidOperation(InvalidOperationException ex)
    {
        return (400, ApiResponse.ErrorResponse(ex.Message, "INVALID_OPERATION"));
    }

    private (int StatusCode, ApiResponse Response) HandleUnknownException(Exception ex)
    {
        // In production, don't expose internal error details
        var message = _environment.IsDevelopment() 
            ? ex.Message 
            : "An unexpected error occurred. Please try again later.";

        return (500, ApiResponse.ErrorResponse(message, "INTERNAL_ERROR"));
    }

    private void LogException(Exception exception, int statusCode)
    {
        if (statusCode >= 500)
        {
            _logger.LogError(exception, "An unhandled exception occurred: {Message}", exception.Message);
        }
        else if (statusCode >= 400)
        {
            _logger.LogWarning("A handled exception occurred: {ExceptionType} - {Message}", 
                exception.GetType().Name, exception.Message);
        }
    }
}

/// <summary>
/// Extension methods for registering the exception handling middleware
/// </summary>
public static class ExceptionHandlingMiddlewareExtensions
{
    public static IApplicationBuilder UseGlobalExceptionHandling(this IApplicationBuilder app)
    {
        return app.UseMiddleware<ExceptionHandlingMiddleware>();
    }
}

