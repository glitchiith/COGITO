using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class UIBinder : MonoBehaviour
{
    // [SerializeField] private Button resetButton;
    [SerializeField] private Button menuButton;
    [SerializeField] private Button submitButton;
    public GameObject WinCredits; // Reference to the ScoreManager GameObject
    public GameObject Both; // Reference to the ScoreManager GameObject
    public TextMeshProUGUI deathText, scoreText; // Reference to the TextMeshProUGUI component of the ScoreManager GameObject
    // RectTransform rectTransform; // Reference to the RectTransform component of the ScoreManager GameObject

    void Start()
    {
        scoreText.text = ScoreManager.Instance.Score.ToString(); // Update the text with the current score
        WinCredits.SetActive(LevelLoader.instance.hasWon); // Set the active state based on the HasWon property
        if(!LevelLoader.instance.hasWon)
        {
            deathText.text = LevelLoader.instance.deathString; // Update the text with the current score
            Both.GetComponent<RectTransform>().anchoredPosition = new Vector2(250f, 0); // Center the Both panel
        }
        var sm = ScoreManager.Instance; // your singleton
        // GameObject fc = GameObject.Find("FrontendCaller");

        // resetButton.onClick.AddListener(sm.ResetScore);
        // addButton.onClick.AddListener(sm.AddScore);
        menuButton.onClick.AddListener(() => LevelLoader.instance.LoadLevel(0));
        submitButton.onClick.AddListener(gameObject.GetComponent<OnSubmit>().SubmitCurrentScore);
    }
}   