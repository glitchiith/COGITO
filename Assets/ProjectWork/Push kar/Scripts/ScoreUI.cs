using TMPro;
using UnityEngine;

public class ScoreUI : MonoBehaviour
{
    [SerializeField] private TMP_Text scoreText;

    private bool isSubscribed;

    private void OnEnable()
    {
        TrySubscribe();
    }

    private void Start()
    {
        TrySubscribe();
    }

    private void OnDisable()
    {
        Unsubscribe();
    }

    private void TrySubscribe()
    {
        if (isSubscribed)
            return;

        if (ScoreManager.Instance == null)
            return;

        ScoreManager.Instance.OnScoreChanged += UpdateScore;
        isSubscribed = true;

        // Initialize the UI with the current score
        UpdateScore(ScoreManager.Instance.Score);
    }

    private void Unsubscribe()
    {
        if (!isSubscribed)
            return;

        if (ScoreManager.Instance != null)
        {
            ScoreManager.Instance.OnScoreChanged -= UpdateScore;
        }

        isSubscribed = false;
    }

    private void UpdateScore(int newScore)
    {
        Debug.Log($"UI received score: {newScore}");
        scoreText.text = newScore.ToString();
    }
}