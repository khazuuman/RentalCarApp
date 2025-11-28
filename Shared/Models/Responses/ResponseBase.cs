using Shared.Models.Responses;

namespace Shared.Models.Response
{
    public class ResponseBase<T>
    {
        public bool Success { get; set; }
        public string Message { get; set; }
        public T Data { get; set; }
        public List<ErrorResponse> Errors { get; set; }
        public int StatusCode { get; set; }

        public ResponseBase()
        {
            Errors = new List<ErrorResponse>();
        }

        public ResponseBase(bool success, string message, T data = default, int statusCode = 200)
        {
            Success = success;
            Message = message;
            Data = data;
            StatusCode = statusCode;
            Errors = new List<ErrorResponse>();
        }

        public static ResponseBase<T> SuccessResponse(T data, string message = "Success")
        {
            return new ResponseBase<T>
            {
                Success = true,
                Message = message,
                Data = data,
                StatusCode = 200
            };
        }

        public static ResponseBase<T> ErrorResponse(string message, int statusCode = 400, List<ErrorResponse> errors = null)
        {
            return new ResponseBase<T>
            {
                Success = false,
                Message = message,
                StatusCode = statusCode,
                Errors = errors ?? new List<ErrorResponse>()
            };
        }

        public static ResponseBase<T> NotFoundResponse(string message = "Resource not found")
        {
            return new ResponseBase<T>
            {
                Success = false,
                Message = message,
                StatusCode = 404,
                Errors = new List<ErrorResponse>()
            };
        }

        public static ResponseBase<T> UnauthorizedResponse(string message = "Unauthorized access")
        {
            return new ResponseBase<T>
            {
                Success = false,
                Message = message,
                StatusCode = 401,
                Errors = new List<ErrorResponse>()
            };
        }
    }
}
