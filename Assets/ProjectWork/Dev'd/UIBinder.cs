using UnityEngine;
using UnityEngine.UI;

public class UIBinder : MonoBehaviour
{
    [SerializeField] private Button resetButton;
    [SerializeField] private Button addButton;
    [SerializeField] private Button submitButton;
    public GameObject fc;

    void Start()
    {
        var sm = ScoreManager.Instance; // your singleton
        // GameObject fc = GameObject.Find("FrontendCaller");

        resetButton.onClick.AddListener(sm.ResetScore);
        // addButton.onClick.AddListener(sm.AddScore);
        addButton.onClick.AddListener(() => ScoreManager.Instance.AddScore(20));
        submitButton.onClick.AddListener(fc.GetComponent<OnSubmit>().SubmitCurrentScore);
    }
}   