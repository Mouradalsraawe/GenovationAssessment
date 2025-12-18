namespace Genovation.Assessment.Api.Exceptions;

/// <summary>
/// Base exception for API errors
/// </summary>
public abstract class ApiException : Exception
{
    public string ErrorCode { get; }
    public int StatusCode { get; }

    protected ApiException(string message, string errorCode, int statusCode) 
        : base(message)
    {
        ErrorCode = errorCode;
        StatusCode = statusCode;
    }
}

/// <summary>
/// Exception for resource not found (404)
/// </summary>
public class NotFoundException : ApiException
{
    public NotFoundException(string message = "Resource not found") 
        : base(message, "NOT_FOUND", 404) { }

    public NotFoundException(string resourceName, object key) 
        : base($"{resourceName} with id '{key}' was not found", "NOT_FOUND", 404) { }
}

/// <summary>
/// Exception for bad request (400)
/// </summary>
public class BadRequestException : ApiException
{
    public IDictionary<string, string[]>? ValidationErrors { get; }

    public BadRequestException(string message = "Bad request") 
        : base(message, "BAD_REQUEST", 400) { }

    public BadRequestException(string message, IDictionary<string, string[]> validationErrors) 
        : base(message, "VALIDATION_ERROR", 400)
    {
        ValidationErrors = validationErrors;
    }
}

/// <summary>
/// Exception for unauthorized access (401)
/// </summary>
public class UnauthorizedException : ApiException
{
    public UnauthorizedException(string message = "Unauthorized access") 
        : base(message, "UNAUTHORIZED", 401) { }
}

/// <summary>
/// Exception for forbidden access (403)
/// </summary>
public class ForbiddenException : ApiException
{
    public ForbiddenException(string message = "Access forbidden") 
        : base(message, "FORBIDDEN", 403) { }
}

/// <summary>
/// Exception for conflict (409) - e.g., duplicate resource
/// </summary>
public class ConflictException : ApiException
{
    public ConflictException(string message = "Resource conflict") 
        : base(message, "CONFLICT", 409) { }
}

/// <summary>
/// Exception for internal server error (500)
/// </summary>
public class InternalServerException : ApiException
{
    public InternalServerException(string message = "An internal error occurred") 
        : base(message, "INTERNAL_ERROR", 500) { }
}

