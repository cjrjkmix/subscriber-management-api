using System.Diagnostics;

namespace SubscriberApi.Web.Components.Middlewares
{
    public class RequestLoggingMiddleware
    {
        private readonly RequestDelegate _next;
        private readonly ILogger<RequestLoggingMiddleware> _logger;

        public RequestLoggingMiddleware(RequestDelegate next, ILogger<RequestLoggingMiddleware> logger)
        {
            _next = next;
            _logger = logger;
        }

        public async Task InvokeAsync(HttpContext context) {

            if (context.Request.Path.StartsWithSegments("/swagger"))
            {
                await _next(context);
                return;
            }

            var stopwatch = Stopwatch.StartNew();

            using (_logger.BeginScope(new Dictionary<string, object>
            {
                ["RequestID"] = context.TraceIdentifier
            }))
            {
                _logger.LogInformation(
                    "Request starting: {Method} {Path}",
                    context.Request.Method,
                    context.Request.Path);

                try
                {
                    await _next(context);
                }
                finally
                {
                    stopwatch.Stop();

                    var requestElapsedMs = stopwatch.ElapsedMilliseconds;
                    const long requestThresholdMs = 500;

                    if (requestElapsedMs > requestThresholdMs)
                    {
                        _logger.LogWarning(
                            "SLOW_REQUEST: {Method} {Path} => {StatusCode} in {Elapsed}ms",
                            context.Request.Method,
                            context.Request.Path,
                            context.Response.StatusCode,
                            requestElapsedMs);
                    }
                    else
                    {
                        _logger.LogInformation(
                            "Request finished: {Method} {Path} => {StatusCode} in {Elapsed}ms",
                            context.Request.Method,
                            context.Request.Path,
                            context.Response.StatusCode,
                            requestElapsedMs);
                    }
                }
            }
        }
    }
}
