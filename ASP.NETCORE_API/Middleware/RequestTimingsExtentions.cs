using System.Diagnostics;

namespace ASP.NETCORE_API.Middleware
{
    public record DatabaseTiming(string Name, double DurationMs);

    public static class RequestTimingExtensions
    {
        public const string DatabaseTimingsKey = "DatabaseTimings";

        public static async Task MeasureDbAsync(this HttpContext context, string name, Func<Task> operation)
        {
            Stopwatch stopwatch = Stopwatch.StartNew();

            try
            {
                await operation();
            }
            finally
            {
                stopwatch.Stop();

                if (context.Items[DatabaseTimingsKey]
                    is not List<DatabaseTiming> timings)
                {
                    timings = new List<DatabaseTiming>();
                    context.Items[DatabaseTimingsKey] = timings;
                }

                timings.Add(new DatabaseTiming(
                    name,
                    stopwatch.Elapsed.TotalMilliseconds
                ));
            }
        }

        public static async Task<T> MeasureDbAsync<T>(this HttpContext context, string name, Func<Task<T>> operation)
        {
            Stopwatch stopwatch = Stopwatch.StartNew();

            try
            {
                return await operation();
            }
            finally
            {
                stopwatch.Stop();

                if (context.Items[DatabaseTimingsKey]
                    is not List<DatabaseTiming> timings)
                {
                    timings = new List<DatabaseTiming>();
                    context.Items[DatabaseTimingsKey] = timings;
                }

                timings.Add(new DatabaseTiming(
                    name,
                    stopwatch.Elapsed.TotalMilliseconds
                ));
            }
        }
    }
}
