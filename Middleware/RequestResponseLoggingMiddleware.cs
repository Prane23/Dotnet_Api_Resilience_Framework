using Error_Handling.Utilities;
using Serilog;
using System.Text;

namespace Error_Handling.Middleware
{

    public class RequestResponseLoggingMiddleware
    {
        private readonly RequestDelegate _next;

        public RequestResponseLoggingMiddleware(RequestDelegate next)
        {
            _next = next;
        }

        public async Task Invoke(HttpContext context)
        {
            // Enable buffering so we can read the request body multiple times
            context.Request.EnableBuffering();
            //Add Body Size Limit
            if (context.Request.ContentLength > 1024 * 1024)
            {
                Log.Warning("Request body too large to log. TraceId={TraceId}", context.TraceIdentifier);
                await _next(context);
                return;
            }

            //Log Only JSON Requests

            if (context.Request.ContentType == null ||
               !context.Request.ContentType.Contains("application/json", StringComparison.OrdinalIgnoreCase))
            {
                await _next(context);
                return;
            }


            // Read Request body
            string requestBody = "";
            if (context.Request.ContentLength > 0)
            {
                using var reader = new StreamReader(
                    context.Request.Body,
                    encoding: Encoding.UTF8,
                    detectEncodingFromByteOrderMarks: false,
                    bufferSize: 1024,
                    leaveOpen: true);

                requestBody = await reader.ReadToEndAsync();

                // Reset stream so next middleware can read it
                context.Request.Body.Position = 0;
                // Mask sensitive info
                requestBody = JsonScrubber.Scrub(requestBody);
            }

            Log.Information(
                "REQUEST: {Method} {Path} Body={Body} TraceId={TraceId}",
                context.Request.Method,
                context.Request.Path,
                requestBody,
                context.TraceIdentifier);

            // Capture the response body
            var originalResponseBody = context.Response.Body;
            using var newResponseBody = new MemoryStream();
            context.Response.Body = newResponseBody;

            // Continue pipeline
            await _next(context);

            // Read response
            context.Response.Body.Seek(0, SeekOrigin.Begin);
            string responseBody = await new StreamReader(context.Response.Body).ReadToEndAsync();
            // Mask sensitive info
            responseBody = JsonScrubber.Scrub(responseBody);

            context.Response.Body.Seek(0, SeekOrigin.Begin);

            Log.Information(
                "RESPONSE: {StatusCode} {Path} Body={Body} TraceId={TraceId}",
                context.Response.StatusCode,
                context.Request.Path,
                responseBody,
                context.TraceIdentifier);

            // Copy back to actual response stream
            await newResponseBody.CopyToAsync(originalResponseBody);
        }
    }
}
