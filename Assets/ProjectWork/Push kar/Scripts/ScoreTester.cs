using UnityEngine;

public class ScoreTester : MonoBehaviour
{
    private void Start()
    {
        if (ScoreManager.Instance != null)
            ScoreManager.Instance.OnScoreChanged += TestScoreChanged;
    }

    private void OnDestroy()
    {
        if (ScoreManager.Instance != null)
            ScoreManager.Instance.OnScoreChanged -= TestScoreChanged;
    }

    private void TestScoreChanged(int newScore)
    {
        Debug.Log($"Score changed: {newScore}");
    }
}
