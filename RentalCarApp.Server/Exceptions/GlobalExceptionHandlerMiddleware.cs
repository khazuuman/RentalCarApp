using Shared.Models.Response;
using Shared.Models.Responses;
using System.Security.Authentication;

namespace RentalCarApp.Server.Exceptions
{
    public class GlobalExceptionHandlerMiddleware
    {
        private readonly RequestDelegate _next;
        private readonly ILogger<GlobalExceptionHandlerMiddleware> _logger;

        public GlobalExceptionHandlerMiddleware(RequestDelegate next, ILogger<GlobalExceptionHandlerMiddleware> logger)
        {
            _next = next;
            _logger = logger;
        }

        public async Task InvokeAsync(HttpContext context)
        {
            try
            {
                await _next(context);
            }
            catch (Exception ex)
            {
                await HandleExceptionAsync(context, ex);
            }
        }

        private async Task HandleExceptionAsync(HttpContext context, Exception exception)
        {
            context.Response.ContentType = "application/json";

            var response = exception switch
            {
                AuthenticationException authEx => (
                    ResponseBase<object>.UnauthorizedResponse(authEx.Message),
                    StatusCodes.Status401Unauthorized
                ),
                ValidationException valEx => (
                    ResponseBase<object>.ErrorResponse(valEx.Message, StatusCodes.Status400BadRequest, valEx.Errors),
                    StatusCodes.Status400BadRequest
                ),
                NotFoundException notFoundEx => (
                    ResponseBase<object>.NotFoundResponse(notFoundEx.Message),
                    StatusCodes.Status404NotFound
                ),
                SystemException sysEx => (
                    ResponseBase<object>.ErrorResponse("A system error occurred", StatusCodes.Status500InternalServerError),
                    StatusCodes.Status500InternalServerError
                ),
                UnknownException unknownEx => (
                   ResponseBase<object>.ErrorResponse(unknownEx.Message, StatusCodes.Status500InternalServerError),
                   StatusCodes.Status500InternalServerError
               ),
                _ => (
                    ResponseBase<object>.ErrorResponse("An unexpected error occurred", StatusCodes.Status500InternalServerError),
                    StatusCodes.Status500InternalServerError
                )

            };

            context.Response.StatusCode = response.Item2;
            _logger.LogError(exception, "Exception occurred: {Message}", exception.Message);

            await context.Response.WriteAsJsonAsync(response.Item1);
        }
    }
    public class AuthenticationException : Exception
    {
        public AuthenticationException(string message) : base(message) { }
    }

    public class NotFoundException : Exception
    {
        public NotFoundException(string message) : base(message) { }
    }

    public class ValidationException : Exception
    {
        public List<ErrorResponse> Errors { get; set; }
        public ValidationException(string? message, List<ErrorResponse>? errors = null) : base(message) { Errors = errors ?? new List<ErrorResponse>(); ; }
    }

    public class SystemException : Exception
    {
        public SystemException(string message, Exception innerException)
            : base(message, innerException) { }
    }
    public class UnknownException : Exception
    {
        public UnknownException(string message = "An unknown error has occurred.", Exception? inner = null)
            : base(message, inner)
        {
        }
    }


}
