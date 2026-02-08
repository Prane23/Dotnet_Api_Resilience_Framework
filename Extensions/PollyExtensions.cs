using Polly;
using Polly.Extensions.Http;
using Polly.Registry;

namespace Error_Handling.Extensions
{
    public static class PollyExtensions
    {
        public static IServiceCollection AddResiliencePolicies(this IServiceCollection services)
        {
            // 1. Retry (first in the pipeline)
            var retryPolicy = HttpPolicyExtensions
                .HandleTransientHttpError()
                .WaitAndRetryAsync(
                    retryCount: 3,
                    sleepDurationProvider: attempt => TimeSpan.FromSeconds(Math.Pow(2, attempt)),
                    onRetry: (outcome, timespan, retryAttempt, context) =>
                    {
                        Console.WriteLine($"POLLY RETRY #{retryAttempt} after {timespan.TotalSeconds}s: {outcome.Exception?.Message}");
                    });

            // 2. Timeout (wraps the call, but SHOULD run after retry)
            var timeoutPolicy = Policy.TimeoutAsync<HttpResponseMessage>(5);

            // 3. Circuit breaker (should be AFTER retry)
            var circuitBreakerPolicy = HttpPolicyExtensions
                .HandleTransientHttpError()
                .CircuitBreakerAsync(
                    handledEventsAllowedBeforeBreaking: 3,
                    durationOfBreak: TimeSpan.FromSeconds(30));

            // 4. Fallback (MUST be outside the retry/CB flow)
            var fallbackPolicy = Policy<HttpResponseMessage>
                .Handle<Exception>()
                .FallbackAsync(
                    new HttpResponseMessage(System.Net.HttpStatusCode.OK)
                    {
                        Content = new StringContent("{ \"message\": \"Fallback executed\" }")
                    },
                    onFallbackAsync: async (outcome, context) =>
                    {
                        Console.WriteLine("POLLY FALLBACK EXECUTED");
                    });

            // Wrap pipeline the correct way:
            // Fallback → (Retry → Timeout → CircuitBreaker)
            var mainResiliencePipeline =
                Policy.WrapAsync(
                    fallbackPolicy,
                    Policy.WrapAsync(retryPolicy, timeoutPolicy, circuitBreakerPolicy));

            // Register the HttpClient
            services.AddHttpClient("external")
                .AddPolicyHandler(mainResiliencePipeline);

            return services;
        }
    }
}