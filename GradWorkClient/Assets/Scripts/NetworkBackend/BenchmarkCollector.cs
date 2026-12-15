using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using UnityEngine;

namespace GradWork.NetworkBackend
{
    public class BenchmarkCollector : MonoBehaviour
    {
        private readonly List<RequestMeasurement> _measurements = new();

        public void AddMeasurement(RequestMeasurement measurement)
        {
            _measurements.Add(measurement);
        }

        public void ExportToCSV(string fileName)
        {
            if (_measurements.Count == 0)
            {
                Debug.LogWarning("No measurements to export.");
                return;
            }

            // Get all database timing names used in this run.
            var dbMetrics = _measurements
                .SelectMany(m => m.DatabaseTimingsMs.Keys)
                .Distinct()
                .OrderBy(k => k)
                .ToList();

            StringBuilder csv = new();

            // Header
            List<string> headers = new()
            {
                "RunID",
                "API",
                "Endpoint",
                "Method",
                "RequestNumber",
                "StatusCode",
                "Success",
                "EndToEndMs",
                "APIProcessingMs",
                "ResponseReadMs",
                "DeserializationMs",
                "ResponseBytes"
            };

            headers.AddRange(dbMetrics.Select(k => $"{k}Ms"));

            csv.AppendLine(string.Join(",", headers.Select(EscapeCsv)));

            // Rows
            foreach (RequestMeasurement m in _measurements)
            {
                List<string> row = new()
            {
                EscapeCsv(m.RunId),
                EscapeCsv(m.API),
                EscapeCsv(m.Endpoint),
                EscapeCsv(m.Method),
                m.RequestNumber.ToString(),
                m.StatusCode.ToString(),
                m.Success.ToString().ToLowerInvariant(),
                Format(m.EndToEndMs),
                FormatNullable(m.APIProcessingMs),
                FormatNullable(m.ResponseReadMs),
                FormatNullable(m.DeserializationMs),
                m.ResponseBytes.ToString()
            };

                foreach (string metric in dbMetrics)
                {
                    row.Add(m.DatabaseTimingsMs.TryGetValue(metric, out double value)
                        ? Format(value)
                        : "");
                }

                csv.AppendLine(string.Join(",", row));
            }

            string path = Path.Combine(
                Application.persistentDataPath,
                fileName
            );

            File.WriteAllText(path, csv.ToString(), new UTF8Encoding(false));

            Debug.Log($"Benchmark data exported to: {path}");
        }

        private static string Format(double value)
        {
            return value.ToString("F4", CultureInfo.InvariantCulture);
        }

        private static string FormatNullable(double? value)
        {
            return value.HasValue ? Format(value.Value) : "";
        }

        private static string EscapeCsv(string value)
        {
            value ??= "";

            if (value.Contains(',') || value.Contains('"') ||
                value.Contains('\n') || value.Contains('\r'))
            {
                return $"\"{value.Replace("\"", "\"\"")}\"";
            }

            return value;
        }
    }
}
