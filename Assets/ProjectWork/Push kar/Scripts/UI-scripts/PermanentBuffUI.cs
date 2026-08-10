using UnityEngine;
using TMPro;

public class PermanentBuffUI : MonoBehaviour
{
    [SerializeField] private BuffManager buffManager;
    [SerializeField] private TMP_Text[] buffTexts;

    private void OnEnable()
    {
        buffManager.OnPermanentBuffsChanged += UpdateUI;
    }

    private void OnDisable()
    {
        buffManager.OnPermanentBuffsChanged -= UpdateUI;
    }

    private void Start()
    {
        UpdateUI();
    }

    public void UpdateUI()
    {
        var buffs = buffManager.GetPermanentBuffs();

        for (int i = 0; i < buffTexts.Length; i++)
        {
            if (i < buffs.Count)
            {
                buffTexts[i].text = buffs[i].BuffName;
            }
            else
            {
                buffTexts[i].text = "Empty";
            }
        }
    }
}