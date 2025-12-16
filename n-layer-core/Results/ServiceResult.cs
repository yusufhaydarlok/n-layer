using n_layer_core.Constants;
using System.Net;
using System.Text.Json.Serialization;

namespace n_layer_core.Results
{
    public class ServiceResult
    {
        public string? ErrorCode { get; set; }
        public List<string>? ErrorMessage { get; set; }

        [JsonIgnore] public bool IsSuccess => ErrorMessage == null || ErrorMessage.Count == 0;
        [JsonIgnore] public bool IsFail => !IsSuccess;
        [JsonIgnore] public HttpStatusCode Status { get; set; }

        public static ServiceResult Success(HttpStatusCode status = HttpStatusCode.OK)
        {
            return new ServiceResult { Status = status };
        }

        public static ServiceResult Fail(string errorMessage, HttpStatusCode status)
        {
            return Fail(errorMessage, errorCode: null, status: status);
        }

        public static ServiceResult Fail(string errorMessage, string? errorCode = null, HttpStatusCode status = HttpStatusCode.BadRequest)
        {
            ArgumentException.ThrowIfNullOrWhiteSpace(errorMessage);

            return new ServiceResult
            {
                Status = status,
                ErrorCode = errorCode ?? ErrorCodes.Unknown,
                ErrorMessage = [errorMessage]
            };
        }

        public static ServiceResult Fail(List<string> errorMessage, string? errorCode = null, HttpStatusCode status = HttpStatusCode.BadRequest)
        {
            ArgumentNullException.ThrowIfNull(errorMessage);

            if (errorMessage.Count == 0)
                throw new ArgumentException("Error message cannot be empty.", nameof(errorMessage));

            return new ServiceResult
            {
                Status = status,
                ErrorCode = errorCode ?? ErrorCodes.Unknown,
                ErrorMessage = errorMessage
            };
        }
    }

    public class ServiceResult<T>
    {
        public T? Data { get; set; }
        public string? ErrorCode { get; set; }
        public List<string>? ErrorMessage { get; set; }

        [JsonIgnore] public bool IsSuccess => ErrorMessage == null || ErrorMessage.Count == 0;
        [JsonIgnore] public bool IsFail => !IsSuccess;
        [JsonIgnore] public HttpStatusCode Status { get; set; }
        [JsonIgnore] public string? UrlAsCreated { get; set; }

        public static ServiceResult<T> Success(T data, HttpStatusCode status = HttpStatusCode.OK)
        {
            ArgumentNullException.ThrowIfNull(data);

            return new ServiceResult<T>
            {
                Data = data,
                Status = status
            };
        }

        public static ServiceResult<T> SuccessAsCreated(T data, string urlAsCreated)
        {
            ArgumentNullException.ThrowIfNull(data);
            ArgumentException.ThrowIfNullOrWhiteSpace(urlAsCreated);

            return new ServiceResult<T>
            {
                Data = data,
                Status = HttpStatusCode.Created,
                UrlAsCreated = urlAsCreated
            };
        }

        public static ServiceResult<T> Fail(string errorMessage, HttpStatusCode status)
        {
            return Fail(errorMessage, errorCode: null, status: status);
        }

        public static ServiceResult<T> Fail(string errorMessage, string? errorCode = null, HttpStatusCode status = HttpStatusCode.BadRequest)
        {
            ArgumentException.ThrowIfNullOrWhiteSpace(errorMessage);

            return new ServiceResult<T>
            {
                ErrorMessage = [errorMessage],
                ErrorCode = errorCode ?? ErrorCodes.Unknown,
                Status = status
            };
        }

        public static ServiceResult<T> Fail(List<string> errorMessage, string? errorCode = null, HttpStatusCode status = HttpStatusCode.BadRequest)
        {
            ArgumentNullException.ThrowIfNull(errorMessage);

            if (errorMessage.Count == 0)
                throw new ArgumentException("Error message cannot be empty.", nameof(errorMessage));

            return new ServiceResult<T>
            {
                ErrorMessage = errorMessage,
                ErrorCode = errorCode ?? ErrorCodes.Unknown,
                Status = status
            };
        }
    }
}
