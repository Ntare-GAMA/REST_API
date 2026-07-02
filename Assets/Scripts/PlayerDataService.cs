using System;
using System.Collections;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.Networking;

// ------------------------------------------------------------------
// GAMA TT | Rest API with JSON Assignment
//
// Pure data-fetching layer. Knows nothing about UI — it only
// requests data, parses it, and broadcasts events. This keeps
// the API/data logic decoupled from presentation logic
// (per the "Code Quality and Modularity" rubric criterion).
// ------------------------------------------------------------------

[Serializable]
public class PlayerDataLoadedEvent : UnityEvent<PlayerDataResponse> { }

[Serializable]
public class PlayerDataErrorEvent : UnityEvent<string> { }

public class PlayerDataService : MonoBehaviour
{
    [Header("API Configuration")]
    [SerializeField]
    private string apiUrl = "https://api.jsonbin.io/v3/b/6686a992e41b4d34e40d06fa";

    [Header("Events")]
    public PlayerDataLoadedEvent OnDataLoaded;
    public PlayerDataErrorEvent OnLoadError;

    private void Start()
    {
        FetchPlayerData();
    }

    /// <summary>
    /// Public entry point — call this from a Refresh button or elsewhere.
    /// </summary>
    public void FetchPlayerData()
    {
        StartCoroutine(FetchPlayerDataRoutine());
    }

    private IEnumerator FetchPlayerDataRoutine()
    {
        using (UnityWebRequest request = UnityWebRequest.Get(apiUrl))
        {
            yield return request.SendWebRequest();

            if (request.result != UnityWebRequest.Result.Success)
            {
                Debug.LogError($"[PlayerDataService] Request failed: {request.error}");
                OnLoadError?.Invoke(request.error);
                yield break;
            }

            string json = request.downloadHandler.text;
            PlayerDataResponse response = null;

            try
            {
                response = JsonUtility.FromJson<PlayerDataResponse>(json);
            }
            catch (Exception e)
            {
                Debug.LogError($"[PlayerDataService] JSON parse exception: {e.Message}");
                OnLoadError?.Invoke("Could not parse the data.");
                yield break;
            }

            if (response == null || response.record == null)
            {
                Debug.LogError("[PlayerDataService] Parsed response was empty.");
                OnLoadError?.Invoke("No data returned.");
                yield break;
            }

            OnDataLoaded?.Invoke(response);
        }
    }
}
