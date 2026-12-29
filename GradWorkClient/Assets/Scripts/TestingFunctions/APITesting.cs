using Assets.Scripts.NetworkBackend.DTOs;
using GradWork.NetworkBackend;
using GradWork.NetworkBackend.DTOs;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Threading.Tasks;
using UnityEngine;
using UnityEngine.Networking;

namespace GradWork.Testing
{
    public class APITesting : MonoBehaviour
    {
        public string APINAME = "ASP.NET_CORE";
        public const string GETWORKLOADNAME = "GETWORKLOAD";
        public const string POSTWORKLOADNAME = "POSTWORKLOAD";
        public string FILENAME = $"ExperimentPerformanceData.csv";
        private readonly string _jsonAppType = "application/json";
        public string BaseUrl = "https://localhost:7267/api";
        public BenchmarkCollector BenchmarkCollector;

        public int WarmupRequestsAmount = 100;
        public int TestRequestsAmount = 1000;
        public Vector2Int PlayerRange = new(1, 5);
        public Vector2Int SkillRange = new(1, 6);

        private bool _isRunning = false;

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
                UnityEngine.Debug.Log(json);
            }
        }

        public async void TestUpdatePlayerSkill()
        {
            PlayerSkillDTO obj = await UpdatePlayerSkillAsync(1002, 1, 10, 0);
            UnityEngine.Debug.Log("Tested player update");
        }

        public async Task<PlayerSkillDTO> UpdatePlayerSkillAsync(int playerId, int skillId, int xpGained, int requestNumber = 0)
        {
            PlayerSkillDTO playerSkillDTO = null;

            string endpoint = $"/players/{playerId}/skills/{skillId}";
            string url = BaseUrl + endpoint;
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
                readTime.Stop();
                measurement.ResponseReadMs = readTime.Elapsed.TotalMilliseconds;

                Stopwatch deserializeTime = Stopwatch.StartNew();
                playerSkillDTO = JsonConvert.DeserializeObject<PlayerSkillDTO>(json);
                deserializeTime.Stop();
                measurement.DeserializationMs = deserializeTime.Elapsed.TotalMilliseconds;
            }
            
            BenchmarkCollector.AddMeasurement(measurement);
            return playerSkillDTO;
        }

        public async void TestGetPlayerSkills()
        {
            PlayerStatsDTO obj = await GetPlayerSkillsAsync(1002);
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
                readTime.Stop();
                measurement.ResponseReadMs = readTime.Elapsed.TotalMilliseconds;
                
                Stopwatch deserializeTime = Stopwatch.StartNew();
                playerStatsDTO = JsonConvert.DeserializeObject<PlayerStatsDTO>(json);
                deserializeTime.Stop();
                measurement.DeserializationMs = deserializeTime.Elapsed.TotalMilliseconds;
            }

            BenchmarkCollector.AddMeasurement(measurement);
            return playerStatsDTO;
        }

        public async void TestGetPlayerSkill()
        {
            PlayerSkillDTO obj = await GetPlayerSkillAsync(1002, 1);
            UnityEngine.Debug.Log("Tested player get skills");
        }

        public async Task<PlayerSkillDTO> GetPlayerSkillAsync(int playerId, int skillId, int requestNumber = 0)
        {
            PlayerSkillDTO playerSkillDTO = null;
            string endpoint = $"/players/{playerId}/skills/{skillId}";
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
                UnityEngine.Debug.LogError("Getting player skill response failed: " + request.error);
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
                readTime.Stop();
                measurement.ResponseReadMs = readTime.Elapsed.TotalMilliseconds;

                Stopwatch deserializeTime = Stopwatch.StartNew();
                playerSkillDTO = JsonConvert.DeserializeObject<PlayerSkillDTO>(json);
                deserializeTime.Stop();
                measurement.DeserializationMs = deserializeTime.Elapsed.TotalMilliseconds;
            }

            BenchmarkCollector.AddMeasurement(measurement);
            return playerSkillDTO;
        }       

        public async Task RunRequestsAsync(int amount, Func<int, Task> sendRequest)
        {
            if(amount <= 0)
            {
                UnityEngine.Debug.LogError("No amount specified");
                return;
            }

            for(int requestNumber = 1; requestNumber <= amount; requestNumber++)
            {
                await sendRequest(requestNumber);
            }               
        }

        public async void RunWarmup()
        {
            if(_isRunning)
            {
                UnityEngine.Debug.Log("Warmup is already running..");
                return;
            }

            _isRunning = true;
            BenchmarkCollector.BeginRun(true);

            UnityEngine.Debug.Log("Starting warmup..");

            UnityEngine.Debug.Log("Running Post skill update warmup..");
            await RunRequestsAsync
                (
                    WarmupRequestsAmount,
                    async requestNumber =>
                    {
                        await UpdatePlayerSkillAsync(playerId: 1002, skillId: 1, xpGained: 10, requestNumber: requestNumber);
                    }
                );

            UnityEngine.Debug.Log("Running get player skills warmup..");
            await RunRequestsAsync
                (
                    WarmupRequestsAmount,
                    async requestNumber =>
                    {
                        await GetPlayerSkillsAsync(playerId: 1002, requestNumber: requestNumber);
                    }
                );

            UnityEngine.Debug.Log("Running get player skill warmup..");
            await RunRequestsAsync
                (
                    WarmupRequestsAmount,
                    async requestNumber =>
                    {
                        await GetPlayerSkillAsync(playerId: 1002, skillId: 1, requestNumber: requestNumber); 
                    }
                );            

            UnityEngine.Debug.Log("Warmup complete.. exporting..");
            string filename = $"{APINAME}_Warmup.csv";
            BenchmarkCollector.ExportToCSV(filename);
            UnityEngine.Debug.Log("Finished!");
            _isRunning = false;
        }

        public async void RunGetWorkload()
        {
            if (_isRunning)
            {
                UnityEngine.Debug.Log("Get workload is already running..");
                return;
            }

            _isRunning = true;
            BenchmarkCollector.BeginRun();

            UnityEngine.Debug.Log("Starting GET requests workload..");
            UnityEngine.Debug.Log("Running get player skills..");

            await RunRequestsAsync
                (
                    TestRequestsAmount / 2,
                    async requestNumber =>
                    {
                        await GetPlayerSkillsAsync(playerId: UnityEngine.Random.Range(PlayerRange.x, PlayerRange.y + 1), requestNumber: requestNumber);
                    }
                );

            UnityEngine.Debug.Log("Running get player skill..");
            await RunRequestsAsync
                (
                    TestRequestsAmount / 2,
                    async requestNumber =>
                    {
                        await GetPlayerSkillAsync(playerId: UnityEngine.Random.Range(PlayerRange.x, PlayerRange.y + 1), skillId: UnityEngine.Random.Range(SkillRange.x, SkillRange.y + 1), requestNumber: requestNumber);
                    }
                );

            UnityEngine.Debug.Log("GET workload complete.. exporting..");
            string filename = $"{APINAME}_{GETWORKLOADNAME}.csv";
            BenchmarkCollector.ExportToCSV(filename);
            UnityEngine.Debug.Log("Finished!");
            _isRunning = false;
        }

        public async void RunPostWorkload()
        {
            if (_isRunning)
            {
                UnityEngine.Debug.Log("Post workload is already running..");
                return;
            }

            _isRunning = true;
            BenchmarkCollector.BeginRun();

            UnityEngine.Debug.Log("Starting POST requests workload..");
            UnityEngine.Debug.Log("Running Post skill update..");
            await RunRequestsAsync
                (
                    TestRequestsAmount,
                    async requestNumber =>
                    {
                        await UpdatePlayerSkillAsync(playerId: UnityEngine.Random.Range(PlayerRange.x, PlayerRange.y + 1), skillId: UnityEngine.Random.Range(SkillRange.x, SkillRange.y + 1), xpGained: UnityEngine.Random.Range(0, 100), requestNumber: requestNumber);
                    }
                );

            UnityEngine.Debug.Log("POST workload complete.. exporting..");
            string filename = $"{APINAME}_{POSTWORKLOADNAME}.csv";
            BenchmarkCollector.ExportToCSV(filename);
            UnityEngine.Debug.Log("Finished!");
            _isRunning = false;
        }

        public async void RunExperiment()
        {
            if (_isRunning)
            {
                UnityEngine.Debug.Log("Experiment is already running..");
                return;
            }

            _isRunning = true;
            BenchmarkCollector.BeginRun();

            UnityEngine.Debug.Log("Starting POST requests workload..");
            UnityEngine.Debug.Log("Running Post skill update..");
            await RunRequestsAsync
                (
                    TestRequestsAmount,
                    async requestNumber =>
                    {
                        await UpdatePlayerSkillAsync(playerId: UnityEngine.Random.Range(PlayerRange.x, PlayerRange.y + 1), 
                            skillId: UnityEngine.Random.Range(SkillRange.x, SkillRange.y + 1), 
                            xpGained: UnityEngine.Random.Range(0, 100), requestNumber: requestNumber);
                    }
                );

            UnityEngine.Debug.Log("Starting GET requests workload..");
            UnityEngine.Debug.Log("Running get player skills..");

            await RunRequestsAsync
                (
                    TestRequestsAmount / 2,
                    async requestNumber =>
                    {
                        await GetPlayerSkillsAsync(playerId: UnityEngine.Random.Range(PlayerRange.x, PlayerRange.y + 1), 
                            requestNumber: requestNumber);
                    }
                );

            UnityEngine.Debug.Log("Running get player skill..");
            await RunRequestsAsync
                (
                    TestRequestsAmount / 2,
                    async requestNumber =>
                    {
                        await GetPlayerSkillAsync(playerId: UnityEngine.Random.Range(PlayerRange.x, PlayerRange.y + 1), 
                            skillId: UnityEngine.Random.Range(SkillRange.x, SkillRange.y + 1), 
                            requestNumber: requestNumber);
                    }
                );

            UnityEngine.Debug.Log("POST workload complete.. exporting..");
            BenchmarkCollector.ExportToCSV(FILENAME);
            UnityEngine.Debug.Log("Finished!");
            _isRunning = false;
        }
    }
}
