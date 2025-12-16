using Microsoft.AspNetCore.Mvc;
using n_layer_core.Results;
using n_layer_service.Extensions;
using System.Net;

namespace n_layer_api.Controllers.Abstractions
{
    [Route("api/[controller]")]
    [ApiController]
    public class CustomBaseController : ControllerBase
    {
        [NonAction]
        public IActionResult CreateActionResult<T>(ServiceResult<T> result)
        {
            if (result.IsFail)
            {
                var problemDetails = result.ToProblemDetails(HttpContext);
                return new ObjectResult(problemDetails)
                {
                    StatusCode = problemDetails.Status
                };
            }

            return result.Status switch
            {
                HttpStatusCode.NoContent => NoContent(),
                HttpStatusCode.Created => Created(result.UrlAsCreated, result),
                _ => new ObjectResult(result) { StatusCode = (int)result.Status }
            };
        }

        [NonAction]
        public IActionResult CreateActionResult(ServiceResult result)
        {
            if (result.IsFail)
            {
                var problemDetails = result.ToProblemDetails(HttpContext);
                return new ObjectResult(problemDetails)
                {
                    StatusCode = problemDetails.Status
                };
            }

            return result.Status switch
            {
                HttpStatusCode.NoContent => NoContent(),
                _ => new ObjectResult(result) { StatusCode = (int)result.Status }
            };
        }
    }
}