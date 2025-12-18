using System.Text.Json.Serialization;

namespace Genovation.Assessment.Api.Models;

/// <summary>
/// Standard API response wrapper for consistent response format
/// </summary>
/// <typeparam name="T">Type of the data payload</typeparam>
public class ApiResponse<T>
{
    /// <summary>
    /// Indicates if the request was successful
    /// </summary>
    public bool Success { get; set; }

    /// <summary>
    /// Human-readable message about the result
    /// </summary>
    public string Message { get; set; } = string.Empty;

    /// <summary>
    /// The response data payload (null on error)
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public T? Data { get; set; }

    /// <summary>
    /// Error details (null on success)
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public ErrorDetails? Error { get; set; }

    /// <summary>
    /// Timestamp of the response
    /// </summary>
    public DateTime Timestamp { get; set; } = DateTime.UtcNow;

    /// <summary>
    /// Create a successful response with data
    /// </summary>
    public static ApiResponse<T> SuccessResponse(T data, string message = "Request completed successfully")
    {
        return new ApiResponse<T>
        {
            Success = true,
            Message = message,
            Data = data
        };
    }

    /// <summary>
    /// Create a successful response without data
    /// </summary>
    public static ApiResponse<T> SuccessResponse(string message = "Request completed successfully")
    {
        return new ApiResponse<T>
        {
            Success = true,
            Message = message
        };
    }

    /// <summary>
    /// Create an error response
    /// </summary>
    public static ApiResponse<T> ErrorResponse(string message, string? errorCode = null, IDictionary<string, string[]>? validationErrors = null)
    {
        return new ApiResponse<T>
        {
            Success = false,
            Message = message,
            Error = new ErrorDetails
            {
                Code = errorCode ?? "ERROR",
                Details = validationErrors
            }
        };
    }
}

/// <summary>
/// Non-generic version for responses without data
/// </summary>
public class ApiResponse : ApiResponse<object>
{
    public new static ApiResponse SuccessResponse(string message = "Request completed successfully")
    {
        return new ApiResponse
        {
            Success = true,
            Message = message
        };
    }

    public new static ApiResponse ErrorResponse(string message, string? errorCode = null, IDictionary<string, string[]>? validationErrors = null)
    {
        return new ApiResponse
        {
            Success = false,
            Message = message,
            Error = new ErrorDetails
            {
                Code = errorCode ?? "ERROR",
                Details = validationErrors
            }
        };
    }
}

/// <summary>
/// Error details for failed responses
/// </summary>
public class ErrorDetails
{
    /// <summary>
    /// Error code for programmatic handling
    /// </summary>
    public string Code { get; set; } = "ERROR";

    /// <summary>
    /// Additional error details or validation errors
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public IDictionary<string, string[]>? Details { get; set; }
}

