using Microsoft.AspNetCore.Mvc;
using n_layer_service.Extensions;

namespace n_layer_api.Middlewares
{
    public class ErrorHandlingMiddleware(RequestDelegate next, ILogger<ErrorHandlingMiddleware> logger)
    {
        private readonly RequestDelegate _next = next;
        private readonly ILogger<ErrorHandlingMiddleware> _logger = logger;

        public async Task InvokeAsync(HttpContext httpContext)
        {
            var correlationId = ProblemDetailsExtensions.EnsureCorrelationId(httpContext);

            try
            {
                await _next(httpContext);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Unhandled exception caught. CorrelationId: {CorrelationId}", correlationId);

                var problem = new ProblemDetails
                {
                    Title = "An unexpected error occurred.",
                    Status = StatusCodes.Status500InternalServerError,
                    Detail = "An unexpected error occurred while processing your request.",
                    Type = "https://httpstatuses.com/500",
                    Instance = httpContext.Request.Path
                };

                problem.Extensions[nameof(correlationId)] = correlationId;

                if (!httpContext.Response.HasStarted)
                {
                    httpContext.Response.StatusCode = StatusCodes.Status500InternalServerError;
                    httpContext.Response.ContentType = "application/problem+json";
                    await httpContext.Response.WriteAsJsonAsync(problem);
                }
            }
        }
    }
}
