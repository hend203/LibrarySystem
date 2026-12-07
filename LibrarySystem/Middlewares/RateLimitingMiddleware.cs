using System.Collections.Concurrent;
using Microsoft.AspNetCore.Mvc;

namespace LibrarySystem.Middlewares
{
    // Rate limiting بسيط: لكل IP عدد requests في نافذة زمنية محددة (من appsettings)
    // لو زاد العدد بيرجّع 429 Too Many Requests مع Retry-After
    public class RateLimitingMiddleware(RequestDelegate next, IConfiguration configuration)
    {
        private sealed class ClientWindow
        {
            public readonly Queue<DateTime> Requests = new();
        }

        private static readonly ConcurrentDictionary<string, ClientWindow> _clients = new();

        private readonly int _maxRequests = configuration.GetValue("RateLimiting:MaxRequests", 60);
        private readonly int _windowSeconds = configuration.GetValue("RateLimiting:WindowSeconds", 60);
        private readonly string[] _excludedPaths = configuration.GetSection("RateLimiting:ExcludedPaths").Get<string[]>() ?? Array.Empty<string>();

        public async Task InvokeAsync(HttpContext context)
        {
            if (IsExcluded(context.Request.Path))
            {
                await next(context);
                return;
            }

            var clientKey = context.Connection.RemoteIpAddress?.ToString() ?? "unknown";
            var window = _clients.GetOrAdd(clientKey, _ => new ClientWindow());
            var now = DateTime.UtcNow;
            var windowStart = now.AddSeconds(-_windowSeconds);

            lock (window.Requests)
            {
                while (window.Requests.Count > 0 && window.Requests.Peek() < windowStart)
                    window.Requests.Dequeue();

                if (window.Requests.Count >= _maxRequests)
                {
                    var retryAfter = Math.Max(1, (int)Math.Ceiling((window.Requests.Peek().AddSeconds(_windowSeconds) - now).TotalSeconds));

                    context.Response.StatusCode = StatusCodes.Status429TooManyRequests;
                    context.Response.Headers["Retry-After"] = retryAfter.ToString();

                    var problem = new ProblemDetails
                    {
                        Status = StatusCodes.Status429TooManyRequests,
                        Title = "Rate limit exceeded.",
                        Detail = $"More than {_maxRequests} requests in {_windowSeconds} seconds. Try again in {retryAfter} seconds.",
                        Instance = context.Request.Path
                    };
                    problem.Extensions["traceId"] = context.TraceIdentifier;

                    context.Response.WriteAsJsonAsync(problem, options: null, contentType: "application/problem+json").GetAwaiter().GetResult();
                    return;
                }

                window.Requests.Enqueue(now);
            }

            await next(context);
        }

        private bool IsExcluded(PathString path)
            => _excludedPaths.Any(p => path.StartsWithSegments(p, StringComparison.OrdinalIgnoreCase));
    }
}
