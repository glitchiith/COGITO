using TMPro;
using UnityEngine;

public class PlayerStatsHUD : MonoBehaviour
{
    [SerializeField] private PlayerStats playerStats;

    [Header("Stat Texts")]
    [SerializeField] private TMP_Text strengthText;
    [SerializeField] private TMP_Text defenseText;
    [SerializeField] private TMP_Text speedText;

    public void BindPlayerStats(PlayerStats stats)
    {
        playerStats = stats;
        Refresh();
    }

    private void Update()
    {
        Refresh();
    }

    private void Refresh()
    {
        if (playerStats == null)
            return;

        strengthText.text = $"{playerStats.GetCurrentStat(StatType.Strength):0}";
        defenseText.text = $"{playerStats.GetCurrentStat(StatType.Defense):0}";
        speedText.text = $"{playerStats.GetCurrentStat(StatType.Speed):0}";
    }
}
