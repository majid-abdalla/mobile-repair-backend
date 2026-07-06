using System.Net;
using System.Text.Json;

namespace MobileRepairMangmentSystem.Middleware
{
    public class GlobalExceptionMiddleware
    {
        private readonly RequestDelegate _next;
        private readonly ILogger<GlobalExceptionMiddleware> _logger;

        public GlobalExceptionMiddleware(RequestDelegate next, ILogger<GlobalExceptionMiddleware> logger)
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

        private async Task HandleExceptionAsync(HttpContext context, Exception ex)
        {
            var statusCode = ex switch
            {
                UnauthorizedAccessException => HttpStatusCode.Unauthorized,   // 401
                KeyNotFoundException => HttpStatusCode.NotFound,              // 404
                ArgumentException => HttpStatusCode.BadRequest,               // 400
                InvalidOperationException => HttpStatusCode.Conflict,         // 409
                _ => HttpStatusCode.InternalServerError                       
            };

            if (statusCode == HttpStatusCode.InternalServerError)
            {
                _logger.LogError(ex, "Unhandled exception occurred.");
            }
            else
            {
                _logger.LogWarning(ex, "Handled exception: {ExceptionType}", ex.GetType().Name);
            }

            context.Response.ContentType = "application/json";
            context.Response.StatusCode = (int)statusCode;

            //var response = new
            //{
            //    statusCode = (int)statusCode,
            //    message = statusCode == HttpStatusCode.InternalServerError
            //        ? "An unexpected error occurred. Please try again later."
            //        : ex.Message
            //};

            var response = new
            {
                statusCode = (int)statusCode,
                message = ex.Message,
                exception = ex.ToString()
            };

            await context.Response.WriteAsync(JsonSerializer.Serialize(response));
        }
    }
}