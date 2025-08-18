using System.Net;
using DeliveryRental.Application.Exceptions;

namespace DeliveryRental.Api.Middlewares
{
    public class ExceptionMiddleware
    {
        private readonly RequestDelegate _next;
        private readonly ILogger<ExceptionMiddleware> _logger;

        public ExceptionMiddleware(RequestDelegate next, ILogger<ExceptionMiddleware> logger)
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
                _logger.LogError(ex, "Unhandled exception occurred");
                await HandleExceptionAsync(context, ex);
            }
        }

        private static Task HandleExceptionAsync(HttpContext context, Exception ex)
        {
            var statusCode = HttpStatusCode.InternalServerError;
            var message = "An unexpected error occurred.";

            switch (ex)
            {
                case ConflictException ce:
                    statusCode = HttpStatusCode.Conflict; 
                    message = ce.Message;
                    break;

                case KeyNotFoundException knf:
                    statusCode = HttpStatusCode.NotFound;
                    message = knf.Message;
                    break;

                case ArgumentException ae:
                    statusCode = HttpStatusCode.BadRequest;
                    message = ae.Message;
                    break;

                case InvalidOperationException ioe:
                    statusCode = HttpStatusCode.BadRequest;
                    message = ioe.Message;
                    break;
            }

            context.Response.ContentType = "application/json";
            context.Response.StatusCode = (int)statusCode;

            return context.Response.WriteAsJsonAsync(new
            {
                error = message,
                status = (int)statusCode
            });
        }
    }
}
