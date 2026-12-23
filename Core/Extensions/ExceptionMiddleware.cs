using FluentValidation;
using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Http;
using Amazon.Runtime;

namespace Core.Extensions;

public sealed class GlobalExceptionHandler : IExceptionHandler
{
    public async ValueTask<bool> TryHandleAsync(
        HttpContext httpContext,
        Exception exception,
        CancellationToken cancellationToken)
    {
        var (statusCode, message) = exception switch
        {
            ValidationException validationEx => (StatusCodes.Status400BadRequest, validationEx.Message),
            _ => (StatusCodes.Status500InternalServerError, "Internal Server Error")
        };

        httpContext.Response.StatusCode = statusCode;

        var errorDetails = new ErrorDetails
        {
            StatusCode = statusCode,
            Message = message
        };

        // WriteAsJsonAsync otomatik olarak Content-Type: application/json ayarlar ve serileştirir
        await httpContext.Response.WriteAsJsonAsync(errorDetails, cancellationToken);

        return true; // Hatanın ele alındığını belirtir
    }
}
