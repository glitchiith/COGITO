using TMPro;
using UnityEngine;

public sealed class ScoreDebugHUD : MonoBehaviour
{
    [SerializeField] private TMP_Text readout;

    private ScoreManager scoreManager;

    private void OnEnable()
    {
        Bind();
    }

    private void Start()
    {
        // Start runs after scene objects have completed Awake, including ScoreManager.
        Bind();
    }

    private void OnDisable()
    {
        if (scoreManager == null)
            return;

        scoreManager.OnScoreChanged -= OnScoreChanged;
        scoreManager.OnMultiplierChanged -= OnMultiplierChanged;
        scoreManager = null;
    }

    private void Bind()
    {
        if (scoreManager == null)
        {
            scoreManager = ScoreManager.Instance;
            if (scoreManager != null)
            {
                scoreManager.OnScoreChanged += OnScoreChanged;
                scoreManager.OnMultiplierChanged += OnMultiplierChanged;
            }
        }

        Refresh();
    }

    private void OnScoreChanged(int value)
    {
        Refresh();
    }

    private void OnMultiplierChanged(float value)
    {
        Refresh();
    }

    private void Refresh()
    {
        if (readout == null)
            return;

        readout.text = scoreManager == null
            ? "SCORE --   x--"
            : $"SCORE {scoreManager.Score:N0}   x{scoreManager.Multiplier:0.00}";
    }
}
