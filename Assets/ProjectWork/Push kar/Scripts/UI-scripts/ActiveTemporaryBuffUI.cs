using UnityEngine;
using TMPro;

public class ActiveTemporaryBuffUI : MonoBehaviour
{
    [SerializeField] private BuffManager buffManager;
    [SerializeField] private TMP_Text[] buffTexts;

    private void OnEnable()
    {
        buffManager.OnActiveTemporaryBuffsChanged += UpdateUI;
    }

    private void OnDisable()
    {
        buffManager.OnActiveTemporaryBuffsChanged -= UpdateUI;
    }

    private void Start()
    {
        UpdateUI();
    }

    private void Update()
    {
        UpdateUI();
    }

    private void UpdateUI()
    {
        var buffs = buffManager.GetTemporaryBuffs();

        for (int i = 0; i < buffTexts.Length; i++)
        {
            if (i < buffs.Count)
            {
                buffTexts[i].text =
                    $"{buffs[i].Buff.BuffName}  {buffs[i].RemainingTime:F1}s";
            }
            else
            {
                buffTexts[i].text = "";
            }
        }
    }
}