using System.Diagnostics;
using System.Globalization;

namespace ASP.NETCORE_API.Middleware
{
    public class RequestTimingMiddleware
    {
        private readonly RequestDelegate _next;

        public const string DbDurationKey = "DbDurationMs";

        public RequestTimingMiddleware(RequestDelegate next)
        {
            _next = next;
        }

        public async Task InvokeAsync(HttpContext context)
        {
            var stopwatch = Stopwatch.StartNew();

            context.Response.OnStarting(() =>
            {
                stopwatch.Stop();

                var metrics = new List<string>
                {
                    $"app_dur={stopwatch.Elapsed.TotalMilliseconds.ToString("F3", CultureInfo.InvariantCulture)}"
                };

                if (context.Items.TryGetValue(RequestTimingExtensions.DatabaseTimingsKey, out var dbValue)
                    && dbValue is List<DatabaseTiming> timings)
                {
                    foreach (DatabaseTiming timing in timings)
                    {
                        string duration = timing.DurationMs.ToString(
                            "F3",
                            CultureInfo.InvariantCulture
                        );

                        metrics.Add($"{timing.Name}_dur={duration}");
                    }
                }

                context.Response.Headers["Server-Timing"] =
                    string.Join("; ", metrics);

                return Task.CompletedTask;
            });

            await _next(context);
        }
    }
}
