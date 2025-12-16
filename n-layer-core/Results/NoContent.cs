using System.Net;

namespace n_layer_core.Results
{
    public class NoContent
    {
        public static ServiceResult<NoContent> Success(HttpStatusCode status = HttpStatusCode.NoContent)
        {
            return ServiceResult<NoContent>.Success(new NoContent(), status);
        }

        public static ServiceResult<NoContent> Fail(string errorMessage, string? errorCode = null, HttpStatusCode status = HttpStatusCode.BadRequest)
        {
            return ServiceResult<NoContent>.Fail(errorMessage, errorCode, status);
        }

        public static ServiceResult<NoContent> Fail(List<string> errorMessage, string? errorCode = null, HttpStatusCode status = HttpStatusCode.BadRequest)
        {
            return ServiceResult<NoContent>.Fail(errorMessage, errorCode, status);
        }
    }
}
