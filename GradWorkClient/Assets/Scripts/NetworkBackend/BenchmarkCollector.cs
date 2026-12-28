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
        private string _currentRunId;
        private int _runNumber = 0;

        public void BeginRun(bool isWarmup = false)
        {
            _measurements.Clear();
            _currentRunId = Guid.NewGuid().ToString("N");

            if (isWarmup)
                return;
            _runNumber++;
        }

        public void AddMeasurement(RequestMeasurement measurement)
        {
            measurement.RunId = _currentRunId;
            measurement.RunNumber = _runNumber.ToString();
            _measurements.Add(measurement);
        }

        public void ExportToCSV(string fileName)
        {
            if (_measurements.Count == 0)
            {
                Debug.LogWarning("No measurements to export.");
                return;
            }

            var dbMetrics = _measurements
                .SelectMany(m => m.DatabaseTimingsMs.Keys)
                .Distinct()
                .OrderBy(k => k)
                .ToList();

            List<string> headers = new()
            {
                "RunId",
                "RunNumber",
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

            string path = Path.Combine(Application.persistentDataPath, fileName);
            bool writeHeader = !File.Exists(path) || new FileInfo(path).Length == 0;

            StringBuilder csv = new();

            if (writeHeader)
            {
                csv.AppendLine(string.Join(",", headers.Select(EscapeCsv)));
            }

            foreach (RequestMeasurement m in _measurements)
            {
                List<string> row = new()
                {
                    EscapeCsv(m.RunId),
                    EscapeCsv(m.RunNumber),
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

            File.AppendAllText(path, csv.ToString(), new UTF8Encoding(false));
            _measurements.Clear();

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
