using System.Collections;
using System.Text;
using UnityEngine;
using UnityEngine.Networking;

public class ScoreSender : MonoBehaviour
{
    private const string API_URL = "https://script.google.com/macros/s/AKfycbyJ5UUEr4XUvpkVGEiF9OUDOFAsc0lz6S-wLLuFNOGtmvXa23KKUaBxufTC2y8shhv2rw/exec";

    public void SendScore(string playerName, string game, int score, string redditUsername = "")
    {
        StartCoroutine(SendScoreCoroutine(playerName, game, score, redditUsername));
    }

    private IEnumerator SendScoreCoroutine(string playerName, string game, int score, string redditUsername)
    {
        string json = JsonUtility.ToJson(new ScorePayload
        {
            playerName = playerName,
            game = game,
            score = score,
            redditUsername = redditUsername
        });

        byte[] bodyRaw = Encoding.UTF8.GetBytes(json);

        using (UnityWebRequest request = new UnityWebRequest(API_URL, "POST"))
        {
            request.uploadHandler = new UploadHandlerRaw(bodyRaw);
            request.downloadHandler = new DownloadHandlerBuffer();

            request.SetRequestHeader("Content-Type", "text/plain");

            yield return request.SendWebRequest();

            if (request.result == UnityWebRequest.Result.Success)
            {
                Debug.Log("Score sent: " + request.downloadHandler.text);
            }
            else
            {
                Debug.LogError("Sending error: " + request.error);
            }
        }
    }

    [System.Serializable]
    private class ScorePayload
    {
        public string playerName;
        public string game;
        public int score;
        public string redditUsername;
    }

    public void SendTestScore()
    {
        SendScore("TestPlayer", "Cooking Show", 500, "u/Typ_Z_Rosji");
    }
}