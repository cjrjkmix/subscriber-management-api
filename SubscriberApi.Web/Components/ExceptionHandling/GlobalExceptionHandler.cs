using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using SubscriberApi.Web.Components.Exceptions;

namespace SubscriberApi.Web.Components.ExceptionHandling
{
    public class GlobalExceptionHandler : IExceptionHandler
    {
        private readonly ILogger<GlobalExceptionHandler> _logger;

        public GlobalExceptionHandler(ILogger<GlobalExceptionHandler> logger)
        {
            _logger = logger;
        }

        public async ValueTask<bool> TryHandleAsync(
            HttpContext httpContext,
            Exception exception,
            CancellationToken cancellationToken)
        {
            var isClientGone = httpContext.RequestAborted.IsCancellationRequested;

            var (statusCode, logLevel, title) = exception switch
            {
                OperationCanceledException when !isClientGone => (
                    StatusCodes.Status408RequestTimeout,
                    LogLevel.Warning,
                    "Request canseled"),

                OperationCanceledException => (
                    StatusCodes.Status499ClientClosedRequest,
                    LogLevel.Debug,
                    "Client closed request"),

                NotFoundException => (
                    StatusCodes.Status404NotFound,
                    LogLevel.Warning,
                    "Resource not found"),
                
                SubscriberValidationException => (
                    StatusCodes.Status400BadRequest,
                    LogLevel.Warning,
                    "Validation failed"),
                
                _ => (
                    StatusCodes.Status500InternalServerError,
                    LogLevel.Error,
                    "Internal server error")
            };

            if (logLevel >= LogLevel.Error)
            {
                _logger.LogError(
                    exception,
                    "Unhandled exception for {Method} {Path}",
                    httpContext.Request.Method,
                    httpContext.Request.Path);
            }
            else
            {
                _logger.Log(
                    logLevel,
                    "{ExceptionType} for {Method} {Path}: {Message}",
                    exception.GetType().Name,
                    httpContext.Request.Method,
                    httpContext.Request.Path,
                    exception.Message);
            }

            if (isClientGone)
            {
                return true;
            }

            var detail = exception is IClientSafeException
                ? exception.Message
                : null;

            var problem = new ProblemDetails
            {
                Status = statusCode,
                Title = title,
                Detail = detail,
                Instance = httpContext.Request.Path
            };

            httpContext.Response.StatusCode = statusCode;
            await httpContext.Response.WriteAsJsonAsync(problem, cancellationToken);

            return true;
        }
    }
}
