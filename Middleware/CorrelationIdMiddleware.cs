using Serilog.Context;

namespace Error_Handling.Middleware
{
    public class CorrelationIdMiddleware
    {
        private readonly RequestDelegate _next;

        public CorrelationIdMiddleware(RequestDelegate next)
        {
            _next = next;
        }


        public async Task Invoke(HttpContext context)
        {
            context.TraceIdentifier = Guid.NewGuid().ToString();

            using (LogContext.PushProperty("TraceId", context.TraceIdentifier))
            using (context.RequestServices.GetRequiredService<ILogger<CorrelationIdMiddleware>>()
                   .BeginScope(new Dictionary<string, object>
                   {
                       ["TraceId"] = context.TraceIdentifier
                   }))
            {
                await _next(context);
            }
        }

    }
}
