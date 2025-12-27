using NLog;
using ReportHelperAPI.Exceptions;
using ReportHelperAPI.Models;
using System.Text.Json;

namespace ReportHelperAPI.Middleware
{
    public class ExceptionMiddleware
    {
        private static readonly Logger _logger = LogManager.GetCurrentClassLogger();
        private readonly RequestDelegate _next;

        public ExceptionMiddleware(RequestDelegate next)
        {
            _next = next;
        }

        public async Task InvokeAsync(HttpContext context)
        {
            try
            {
                await _next(context);
            }
            catch (BaseAPIException ex)
            {
                _logger.Warn(ex, BuildLogMessage(context, ex.Message));
                await HandleException(context, ex.StatusCode, ex.Message);
            }
            catch (Exception ex)
            {
                _logger.Error(ex, BuildLogMessage(context, "Unhandled exception"));
                await HandleException(
                    context,
                    StatusCodes.Status500InternalServerError,
                    "An unexpected error occurred.");
            }
        }

        private static async Task HandleException(
            HttpContext context,
            int statusCode,
            string message)
        {
            context.Response.ContentType = "application/json";
            context.Response.StatusCode = statusCode;

            var response = APIResponseModel<object>.Fail(message);
            await context.Response.WriteAsync(
                JsonSerializer.Serialize(response));
        }

        private static string BuildLogMessage(
            HttpContext context,
            string message)
        {
            return $"Message: {message} | " +
                   $"Method: {context.Request.Method} | " +
                   $"Path: {context.Request.Path} | " +
                   $"Query: {context.Request.QueryString} | " +
                   $"IP: {context.Connection.RemoteIpAddress}";
        }

    }
}
