using System;
using System.Collections.Generic;
using System.Globalization;

namespace GradWork.NetworkBackend
{
    public static class ServerTimingParser
    {
        public static Dictionary<string, double> Parse(string header)
        {
            Dictionary<string, double> timings = new();

            if (string.IsNullOrWhiteSpace(header))
                return timings;

            // Parse entries such as: app_dur=123.278; db_player_dur=91.673
            string[] entries = header.Split(';');

            foreach (string entry in entries)
            {
                string[] parts = entry.Trim().Split('=');

                if (parts.Length != 2)
                    continue;

                string key = parts[0].Trim();

                if (key.EndsWith("_dur", StringComparison.OrdinalIgnoreCase) &&
                    TryParseDuration(parts[1], out double duration))
                {
                    string name = key.Substring(0, key.Length - 4);
                    timings[name] = duration;
                }
            }

            // Also support standard Server-Timing entries:
            // app;dur=123.278, db_player;dur=91.673
            string[] metrics = header.Split(',');

            foreach (string metric in metrics)
            {
                string[] parts = metric.Split(';');
                string name = parts[0].Trim();

                foreach (string part in parts)
                {
                    string parameter = part.Trim();

                    if (parameter.StartsWith("dur=", StringComparison.OrdinalIgnoreCase) &&
                        TryParseDuration(parameter.Substring(4), out double duration))
                    {
                        timings[name] = duration;
                        break;
                    }
                }
            }

            return timings;
        }

        private static bool TryParseDuration(string value, out double duration)
        {
            return double.TryParse(
                value.Trim(),
                NumberStyles.Float,
                CultureInfo.InvariantCulture,
                out duration);
        }
    }
}
