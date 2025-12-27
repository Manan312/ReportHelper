using ReportHelperAPI.Models;
using System.Text.Json;

namespace ReportHelperAPI.Middleware
{
    public class ResponseMiddleware
    {
        private readonly RequestDelegate _next;

        public ResponseMiddleware(RequestDelegate next)
        {
            _next = next;
        }

        public async Task InvokeAsync(HttpContext context)
        {
            var originalBodyStream = context.Response.Body;

            using var responseBody = new MemoryStream();
            context.Response.Body = responseBody;

            await _next(context);

            context.Response.Body.Seek(0, SeekOrigin.Begin);
            var bodyText = await new StreamReader(context.Response.Body).ReadToEndAsync();

            context.Response.Body.Seek(0, SeekOrigin.Begin);

            // Skip wrapping for errors & empty responses
            if (!context.Response.ContentType?.Contains("application/json") ?? true)
            {
                await responseBody.CopyToAsync(originalBodyStream);
                return;
            }

            if (context.Response.StatusCode >= 400)
            {
                await responseBody.CopyToAsync(originalBodyStream);
                return;
            }

            var wrappedResponse = APIResponseModel<object>.Success(
                JsonSerializer.Deserialize<object>(bodyText)
            );

            context.Response.Body = originalBodyStream;
            context.Response.ContentType = "application/json";

            await context.Response.WriteAsync(
                JsonSerializer.Serialize(wrappedResponse)
            );
        }
    }
}
