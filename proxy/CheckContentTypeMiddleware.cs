public class CheckContentTypeMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<CheckContentTypeMiddleware> _logger;

    public CheckContentTypeMiddleware(RequestDelegate next, ILogger<CheckContentTypeMiddleware> logger)
    {
        _next = next;
        _logger = logger;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        if (context.Request.Headers.TryGetValue("Content-Type", out var value)) // We have a Content-Type
        {
            if (value.ToString().StartsWith("application/json", StringComparison.OrdinalIgnoreCase)) // Valid Content-Type
            {
                await _next(context); // Continue
            } else
            {
                _logger.LogWarning(
                "Request rejected due to invalid Content-Type. Expected 'application/json' but received '{ContentType}' for {Method} {Path}",
                value.ToString(),
                context.Request.Method,
                context.Request.Path);

                context.Response.StatusCode = StatusCodes.Status415UnsupportedMediaType;
                await context.Response.WriteAsync("Unsupported Content-Type. Expected application/json.");
                return; // Return 415
            }
        } else
        {
            await _next(context); //Continue
        }
    }
}