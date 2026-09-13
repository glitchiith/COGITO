using UnityEngine;
using UnityEngine.UI;
using System.Runtime.InteropServices;
using TMPro;

public class OnSubmit : MonoBehaviour
{
    [SerializeField] private Button submitButton;
    [SerializeField] private TMP_Text statusText;

#if UNITY_WEBGL && !UNITY_EDITOR
    [DllImport("__Internal")]
    private static extern void SubmitScoreToWebsite(int score);
#endif

    public void SubmitCurrentScore()
    {
        if (ScoreManager.Instance == null)
        {
            statusText.text = "Score manager was not found.";
            return;
        }

        int score = ScoreManager.Instance.Score;

        // Prevent accidental double-clicks.
        submitButton.interactable = false;
        statusText.text = "Submitting score...";

        #if UNITY_WEBGL && !UNITY_EDITOR
            SubmitScoreToWebsite(score);
        #else
            Debug.Log($"Would submit score: {score}");
            statusText.text = $"Editor test: {score}";
            submitButton.interactable = true;
        #endif
    }

    // The website will call this after receiving the backend response.
    public void SubmissionSucceeded(string message)
    {
        statusText.text = message;
    }

    public void SubmissionFailed(string message)
    {
        statusText.text = message;
        submitButton.interactable = true;
    }
}