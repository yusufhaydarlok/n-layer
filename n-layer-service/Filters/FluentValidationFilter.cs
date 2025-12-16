using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using n_layer_core.Results;
using n_layer_service.Extensions;

namespace n_layer_service.Filters
{
    public class FluentValidationFilter : IAsyncActionFilter
    {
        public async Task OnActionExecutionAsync(ActionExecutingContext context, ActionExecutionDelegate next)
        {
            if (!context.ModelState.IsValid)
            {
                var validationErrors = context.ModelState
                    .Where(x => x.Value is not null && x.Value.Errors.Count > 0)
                    .ToDictionary(
                        kvp => kvp.Key,
                        kvp => kvp.Value!.Errors.Select(e => e.ErrorMessage).ToArray());

                var validationProblem = ProblemDetailsExtensions.CreateValidationProblemDetails(context.HttpContext, validationErrors);
                context.Result = new ObjectResult(validationProblem)
                {
                    StatusCode = validationProblem.Status
                };
                return;
            }

            await next();
        }
    }
}
