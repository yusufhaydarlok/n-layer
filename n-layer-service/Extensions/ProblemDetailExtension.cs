using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Primitives;
using n_layer_core.Results;
using System.Net;

namespace n_layer_service.Extensions
{
    public static class ProblemDetailsExtensions
    {
        public const string CorrelationIdHeaderName = "X-Correlation-ID";

        public static string EnsureCorrelationId(HttpContext httpContext)
        {
            if (httpContext.Request.Headers.TryGetValue(CorrelationIdHeaderName, out StringValues correlationIdHeader)
                && !StringValues.IsNullOrEmpty(correlationIdHeader)
                && !string.IsNullOrWhiteSpace(correlationIdHeader.ToString()))
            {
                httpContext.TraceIdentifier = correlationIdHeader.ToString();
            }

            if (string.IsNullOrWhiteSpace(httpContext.TraceIdentifier))
            {
                httpContext.TraceIdentifier = Guid.NewGuid().ToString("D");
            }

            httpContext.Response.Headers[CorrelationIdHeaderName] = httpContext.TraceIdentifier;
            return httpContext.TraceIdentifier;
        }

        public static ProblemDetails ToProblemDetails(this ServiceResult result, HttpContext httpContext)
        {
            var correlationId = EnsureCorrelationId(httpContext);
            var problem = CreateProblemDetails(httpContext, result.Status, result.ErrorMessage, result.ErrorCode ?? "Error");

            if (!string.IsNullOrWhiteSpace(result.ErrorCode))
            {
                problem.Extensions[nameof(result.ErrorCode)] = result.ErrorCode;
            }

            AddCommonExtensions(problem, result.ErrorMessage, correlationId);
            return problem;
        }

        public static ProblemDetails ToProblemDetails<T>(this ServiceResult<T> result, HttpContext httpContext)
        {
            var correlationId = EnsureCorrelationId(httpContext);
            var problem = CreateProblemDetails(httpContext, result.Status, result.ErrorMessage, result.ErrorCode ?? "Error");

            if (!string.IsNullOrWhiteSpace(result.ErrorCode))
            {
                problem.Extensions[nameof(result.ErrorCode)] = result.ErrorCode;
            }

            AddCommonExtensions(problem, result.ErrorMessage, correlationId);
            return problem;
        }

        public static ValidationProblemDetails CreateValidationProblemDetails(HttpContext httpContext, IDictionary<string, string[]> errors)
        {
            var correlationId = EnsureCorrelationId(httpContext);

            var validationProblem = new ValidationProblemDetails(errors)
            {
                Title = "One or more validation errors occurred.",
                Status = StatusCodes.Status400BadRequest,
                Type = "https://datatracker.ietf.org/doc/html/rfc9110#name-400-bad-request",
                Instance = httpContext.Request.Path
            };

            validationProblem.Extensions[nameof(correlationId)] = correlationId;
            return validationProblem;
        }

        private static ProblemDetails CreateProblemDetails(HttpContext httpContext, HttpStatusCode statusCode, List<string>? errorMessages, string title)
        {
            return new ProblemDetails
            {
                Status = (int)statusCode,
                Title = title,
                Detail = errorMessages is { Count: > 0 } ? string.Join(" ", errorMessages) : null,
                Instance = httpContext.Request.Path,
                Type = $"https://httpstatuses.com/{(int)statusCode}"
            };
        }

        private static void AddCommonExtensions(ProblemDetails problem, List<string>? errorMessages, string correlationId)
        {
            problem.Extensions[nameof(correlationId)] = correlationId;

            if (errorMessages is { Count: > 0 })
            {
                problem.Extensions[nameof(errorMessages)] = errorMessages;
            }
        }
    }
}
