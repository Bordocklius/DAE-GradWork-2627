using System.Collections.Generic;

namespace GradWork.NetworkBackend
{
    public class RequestMeasurement
    {
        public string RunId;
        public string RunNumber;
        public string API;
        public string Endpoint;
        public string Method;
        public int RequestNumber;

        public long StatusCode;
        public bool Success;

        public double EndToEndMs;
        public double? APIProcessingMs;
        public double? ResponseReadMs;
        public double? DeserializationMs;

        public ulong ResponseBytes;

        // Individual database measurements
        public Dictionary<string, double> DatabaseTimingsMs = new();
    }
}
