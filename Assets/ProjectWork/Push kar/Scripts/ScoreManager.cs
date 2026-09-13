using System;
using UnityEngine;

public class ScoreManager : MonoBehaviour
{
    public static ScoreManager Instance { get; private set; }

    public int Score { get; private set; }

    public event Action<int> OnScoreChanged;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);
    }

    public void AddScore(int amount)
    {
        if (amount < 0)
        {
            Debug.LogWarning("AddScore() received a negative amount. Use RemoveScore() shithead");
            return;
        }

        Score += amount;
        OnScoreChanged?.Invoke(Score);
    }

    public void RemoveScore(int amount)
    {
        if (amount < 0)
        {
            Debug.LogWarning("RemoveScore() received a negative amount, maybe trying adding dumbass");
            return;
        }

        Score = Mathf.Max(0, Score - amount);
        OnScoreChanged?.Invoke(Score);
    }
    public void ResetScore()
    {
        Score = 0;
        OnScoreChanged?.Invoke(Score);
    }
    
    public int GetScore(){
        return Score;
    }
}