using Microsoft.AspNetCore.Mvc;
using SystemTask = System.Threading.Tasks.Task;

namespace LexisNexis.Tasks.Tracker.Api.Middleware
{
    public class ApiKeyMiddleware
    {
        private const string ApiKeyHeaderName = "x-api-key";
        private readonly RequestDelegate _next;
        private readonly IConfiguration _configuration;
        private readonly ILogger<ApiKeyMiddleware> _logger;

        public ApiKeyMiddleware(RequestDelegate next, IConfiguration configuration, ILogger<ApiKeyMiddleware> logger)
        {
            _next      = next;
            _configuration = configuration;
            _logger    = logger;
        }

        public async SystemTask Invoke(HttpContext context)
        {
            if (!context.Request.Headers.TryGetValue(ApiKeyHeaderName, out var extractedKey))
            {
                _logger.LogWarning("[ApiKey] Missing API key on {Path}", context.Request.Path);

                context.Response.StatusCode  = StatusCodes.Status401Unauthorized;
                context.Response.ContentType = "application/problem+json";

                var missing = new ProblemDetails
                {
                    Title  = "Unauthorized",
                    Status = StatusCodes.Status401Unauthorized,
                    Detail = "API key is missing."
                };

                await context.Response.WriteAsJsonAsync(missing);
                return;
            }

            var expectedKey = _configuration["ApiKey"];

            if (!string.Equals(expectedKey, extractedKey, StringComparison.Ordinal))
            {
                _logger.LogWarning("[ApiKey] Invalid API key on {Path}", context.Request.Path);

                context.Response.StatusCode  = StatusCodes.Status403Forbidden;
                context.Response.ContentType = "application/problem+json";

                var invalid = new ProblemDetails
                {
                    Title  = "Forbidden",
                    Status = StatusCodes.Status403Forbidden,
                    Detail = "Invalid API key."
                };

                await context.Response.WriteAsJsonAsync(invalid);
                return;
            }

            await _next(context);
        }
    }
}

