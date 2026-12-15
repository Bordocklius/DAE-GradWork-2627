using System.Threading.Tasks;
using UnityEngine;
using UnityEngine.Networking;
using Newtonsoft.Json;
using System.Collections.Generic;
using Unity.Scripting.LifecycleManagement;

namespace GradWork.NetworkBackend
{
    //public static class APIBackend
    //{
    //    private static readonly string _jsonAppType = "application/json";
    //    [AutoStaticsCleanup] public static string BaseUrl = "https://localhost:7267/api";

    //    private static readonly string _serverTimingsHeader = "Server-Timings";

    //    public static async Task<string> GetStaticResponseAsync()
    //    {
    //        string endpoint = BaseUrl + "/Benchmark/static";
    //        using UnityWebRequest request = UnityWebRequest.Get(endpoint);
    //        await request.SendWebRequest();

    //        if(request.responseCode >= 400)
    //        {
    //            Debug.LogError("Getting static response failed: " + request.error);
    //        }
    //        else if(request.result == UnityWebRequest.Result.Success)
    //        {
    //            string serverTimings = request.GetResponseHeader("Server-Timing");
    //            Dictionary<string, double> timings = ServerTimingParser.Parse(serverTimings);
    //            Debug.Log(timings);

    //            string json = request.downloadHandler.text;
    //            return json;
    //        }

    //        return null;
    //    }
    //}
}

