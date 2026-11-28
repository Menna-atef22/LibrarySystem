namespace LibrarySystem.Middlewares
{
    /// <summary>
    /// Very simple fixed-window rate limiter: at most <see cref="MaxRequests"/> requests
    /// every <see cref="WindowSeconds"/> seconds (shared by all clients).
    /// </summary>
    public class RateLimitingMiddleware(RequestDelegate next)
    {
        private const int MaxRequests = 30;
        private const int WindowSeconds = 10;

        private static readonly object _lock = new();
        private static int _counter = 0;
        private static DateTime _windowStart = DateTime.UtcNow;

        public async Task InvokeAsync(HttpContext context)
        {
            bool limited;

            lock (_lock)
            {
                var now = DateTime.UtcNow;

                if ((now - _windowStart).TotalSeconds >= WindowSeconds)
                {
                    _windowStart = now;
                    _counter = 0;
                }

                _counter++;
                limited = _counter > MaxRequests;
            }

            if (limited)
            {
                context.Response.StatusCode = StatusCodes.Status429TooManyRequests;
                context.Response.Headers["Retry-After"] = WindowSeconds.ToString();
                await context.Response.WriteAsync("Rate Limit Exceeded!");
                return;
            }

            await next(context);
        }
    }
}
