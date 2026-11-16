using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using SMS.API.Common;
using SMS.Domain.Exceptions;
using System.IO;

namespace SMS.API.Middleware;

public class GlobalExceptionHandler : IExceptionHandler
{
    private readonly ILogger<GlobalExceptionHandler> _logger;
    private readonly IHostEnvironment _env;

    public GlobalExceptionHandler(ILogger<GlobalExceptionHandler> logger, IHostEnvironment env)
    {
        _logger = logger;
        _env = env;
    }

    public async ValueTask<bool> TryHandleAsync(HttpContext httpContext, Exception exception, CancellationToken cancellationToken)
    {
        _logger.LogError(exception, "Unhandled exception while processing {Path} {Method}", httpContext.Request.Path, httpContext.Request.Method);

        // Write full exception to debug log file
        try
        {
            var logPath = Path.Combine(Path.GetTempPath(), "sms-error.log");
            var logEntry = $"[{DateTime.UtcNow:yyyy-MM-dd HH:mm:ss}] {httpContext.Request.Method} {httpContext.Request.Path}\n{exception}\n---\n";
            await File.AppendAllTextAsync(logPath, logEntry, cancellationToken);
        }
        catch { }

        int status = 500;
        string code = "INTERNAL_ERROR";
        string message = _env.IsDevelopment() ? exception.Message : "An unexpected error occurred";

        object? details = null;
        if (exception is DomainException de)
        {
            code = de.Code;
            message = de.Message;
            details = de.Details;
            status = de switch
            {
                NotFoundException => 404,
                ForbiddenException => 403,
                ConflictException => 409,
                UnauthorizedException => 401,
                BadRequestException => 400,
                _ => 400
            };
        }

        var traceId = httpContext.TraceIdentifier;
        httpContext.Response.StatusCode = status;
        httpContext.Response.ContentType = "application/json";
        await httpContext.Response.WriteAsJsonAsync(new ErrorResponse
        {
            Error = new ApiError { Code = code, Message = message, Details = details, TraceId = traceId }
        }, cancellationToken);
        return true;
    }
}
