using UnityEngine;

public class GameScore : MonoBehaviour
{
    public static GameScore Instance { get; private set; }

    public int CurrentScore { get; private set; } = 0;

    void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
    }

    public void AddScore(int amount)
    {
        CurrentScore += amount;
        CurrentScore = Mathf.Max(0, CurrentScore);
        Debug.Log("Score: " + CurrentScore);
    }

    public void ResetScore()
    {
        CurrentScore = 0;
    }
}