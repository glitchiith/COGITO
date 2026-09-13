using UnityEngine;

public class ScoreTester : MonoBehaviour
{
    private void Start()
    {
        ScoreManager.Instance.OnScoreChanged += TestScoreChanged;

        ScoreManager.Instance.AddScore(10);
        ScoreManager.Instance.RemoveScore(10);
        ScoreManager.Instance.ResetScore();
    }

    private void TestScoreChanged(int newScore)
    {
        Debug.Log($"Score changed: {newScore}");
    }
}