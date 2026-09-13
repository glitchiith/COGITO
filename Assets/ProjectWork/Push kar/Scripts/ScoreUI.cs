using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

public class ScoreUI : MonoBehaviour
{
    [SerializeField] private TMP_Text scoreText;

    private bool isSubscribed;

    private void Awake()
    {
        DontDestroyOnLoad(gameObject);
        SceneManager.sceneLoaded += OnSceneLoaded;
    }

    private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        scoreText = GameObject.Find("ScoreText")?.GetComponent<TMP_Text>();
        TrySubscribe();
    }

    private void OnDestroy()
    {
        SceneManager.sceneLoaded -= OnSceneLoaded;
    }

    private void TrySubscribe()
    {
        if (isSubscribed) return;
        if (ScoreManager.Instance == null) return;

        ScoreManager.Instance.OnScoreChanged += UpdateScore;
        isSubscribed = true;
        UpdateScore(ScoreManager.Instance.Score);
    }

    private void Unsubscribe()
    {
        if (!isSubscribed) return;
        if (ScoreManager.Instance != null)
            ScoreManager.Instance.OnScoreChanged -= UpdateScore;
        isSubscribed = false;
    }

    private void UpdateScore(int newScore)
    {
        if (scoreText != null)
            scoreText.text = newScore.ToString();
    }
}   