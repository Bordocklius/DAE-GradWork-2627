using Assets.Scripts.NetworkBackend.DTOs;
using GradWork.NetworkBackend;
using GradWork.NetworkBackend.DTOs;
using Newtonsoft.Json;
using System.Collections.Generic;
using System.Diagnostics;
using System.Threading.Tasks;
using UnityEngine;
using UnityEngine.Networking;

namespace GradWork.Testing
{
    public class APITesting : MonoBehaviour
    {
        public const string APINAME = "ASP.NET_CORE";
        private readonly string _jsonAppType = "application/json";
        public string BaseUrl = "https://localhost:7267/api";
        public BenchmarkCollector BenchmarkCollector;

        public int WarmupRequestsAmount = 100;
        public int TestRequestsAmount = 1000;
        public Vector2 PlayerRange = new(1, 5);
        public Vector2 SkillRange = new(1, 6);

        public async void TestStaticBenchmark()
        {
            string endpoint = "/benchmark/static";
            string url = BaseUrl + endpoint;
            using UnityWebRequest request = UnityWebRequest.Get(url);

            RequestMeasurement measurement = new()
            {
                API = APINAME,
                Endpoint = endpoint,
                Method = "GET",
                RequestNumber = 0,
            };

            Stopwatch totalTimer = Stopwatch.StartNew();
            await request.SendWebRequest();
            totalTimer.Stop();

            measurement.EndToEndMs = totalTimer.Elapsed.TotalMilliseconds;
            measurement.StatusCode = request.responseCode;
            measurement.Success = request.result == UnityWebRequest.Result.Success;
            measurement.ResponseBytes = request.downloadedBytes;

            if (request.responseCode >= 400)
            {
                UnityEngine.Debug.LogError("Getting static response failed: " + request.error);
            }
            else if (request.result == UnityWebRequest.Result.Success)
            {
                string serverTiming = request.GetResponseHeader("Server-Timing");             
                Dictionary<string, double> timings = ServerTimingParser.Parse(serverTiming);
                if(timings.TryGetValue("app", out double apiTime))
                    measurement.APIProcessingMs = apiTime;

                foreach(var  timing in timings)
                {
                    if (timing.Key.StartsWith("db"))
                        measurement.DatabaseTimingsMs.Add(timing.Key, timing.Value);
                }

                Stopwatch readTime = Stopwatch.StartNew();
                string json = request.downloadHandler.text;
                readTime.Stop();
                measurement.ResponseReadMs = readTime.Elapsed.TotalMilliseconds;

                BenchmarkCollector.AddMeasurement(measurement);
            }
        }

        public async void TestUpdatePlayerSkill()
        {
            PlayerSkillDTO obj = await UpdatePlayerSkillAsync(1, 1, 10, 0);
            UnityEngine.Debug.Log("Tested player update");
        }

        public async Task<PlayerSkillDTO> UpdatePlayerSkillAsync(int playerId, int skillId, int xpGained, int requestNumber = 0)
        {
            PlayerSkillDTO playerSkillDTO = null;

            string endpoint = $"/players/{playerId}/skills/{skillId}";
            string url = BaseUrl + endpoint;
            //string payload = JsonConvert.SerializeObject(xpGained);
            string payload = xpGained.ToString();
            using UnityWebRequest request = UnityWebRequest.Post(url, payload, _jsonAppType);

            RequestMeasurement measurement = new()
            {
                API = APINAME,
                Endpoint = endpoint,
                Method = "POST",
                RequestNumber = requestNumber,
            };

            Stopwatch totalTimer = Stopwatch.StartNew();
            await request.SendWebRequest();
            totalTimer.Stop();

            measurement.EndToEndMs = totalTimer.Elapsed.TotalMilliseconds;
            measurement.StatusCode = request.responseCode;
            measurement.Success = request.result == UnityWebRequest.Result.Success;
            measurement.ResponseBytes = request.downloadedBytes;

            if (request.result != UnityWebRequest.Result.Success)
            {
                UnityEngine.Debug.LogError("Getting update response failed: " + request.error);
            }
            else if (request.result == UnityWebRequest.Result.Success)
            {
                string serverTiming = request.GetResponseHeader("Server-Timing");
                Dictionary<string, double> timings = ServerTimingParser.Parse(serverTiming);
                if (timings.TryGetValue("app", out double apiTime))
                    measurement.APIProcessingMs = apiTime;

                foreach (var timing in timings)
                {
                    if (timing.Key.StartsWith("db"))
                        measurement.DatabaseTimingsMs.Add(timing.Key, timing.Value);
                }

                Stopwatch readTime = Stopwatch.StartNew();
                string json = request.downloadHandler.text;
                playerSkillDTO = JsonConvert.DeserializeObject<PlayerSkillDTO>(json);
                readTime.Stop();
                measurement.ResponseReadMs = readTime.Elapsed.TotalMilliseconds;
            }
            
            BenchmarkCollector.AddMeasurement(measurement);
            return playerSkillDTO;
        }

        public async void TestGetPlayerSkills()
        {
            PlayerStatsDTO obj = await GetPlayerSkillsAsync(1);
            UnityEngine.Debug.Log("Tested player get skills");
        }

        public async Task<PlayerStatsDTO> GetPlayerSkillsAsync(int playerId, int requestNumber = 0)
        {
            PlayerStatsDTO playerStatsDTO = null;
            string endpoint = $"/players/{playerId}/skills";
            string url = BaseUrl + endpoint;
            using UnityWebRequest request = UnityWebRequest.Get(url);

            RequestMeasurement measurement = new()
            {
                API = APINAME,
                Endpoint = endpoint,
                Method = "GET",
                RequestNumber = requestNumber,
            };

            Stopwatch totalTimer = Stopwatch.StartNew();
            await request.SendWebRequest();
            totalTimer.Stop();

            measurement.EndToEndMs = totalTimer.Elapsed.TotalMilliseconds;
            measurement.StatusCode = request.responseCode;
            measurement.Success = request.result == UnityWebRequest.Result.Success;
            measurement.ResponseBytes = request.downloadedBytes;

            if (request.result != UnityWebRequest.Result.Success)
            {
                UnityEngine.Debug.LogError("Getting player skills response failed: " + request.error);
            }
            else if (request.result == UnityWebRequest.Result.Success)
            {
                string serverTiming = request.GetResponseHeader("Server-Timing");
                Dictionary<string, double> timings = ServerTimingParser.Parse(serverTiming);
                if (timings.TryGetValue("app", out double apiTime))
                    measurement.APIProcessingMs = apiTime;

                foreach (var timing in timings)
                {
                    if (timing.Key.StartsWith("db"))
                        measurement.DatabaseTimingsMs.Add(timing.Key, timing.Value);
                }

                Stopwatch readTime = Stopwatch.StartNew();
                string json = request.downloadHandler.text;
                playerStatsDTO = JsonConvert.DeserializeObject<PlayerStatsDTO>(json);
                readTime.Stop();
                measurement.ResponseReadMs = readTime.Elapsed.TotalMilliseconds;
            }

            BenchmarkCollector.AddMeasurement(measurement);
            return playerStatsDTO;
        }

    }
}
