namespace Nikil.Chakradhari
{
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UI;

public class StoreUiScript : MonoBehaviour
{
    public Buff[] buffs;
    Buff[] displayBuff = {null, null, null};
    public Text[] buffButtonText;
    public PlayerScript playerScript;
    public void buffButtonClicked(int i){
        bool addedBuff = playerScript.buffManager.AddBuff(displayBuff[i]);
        playerScript.UpdateUI();
        if (!addedBuff)
        {
            UIController.getInstance().ShowInfoMessage("No space to add a Buff");
        }
    }
    public void AssignBuffs()
    {
        int added = 0;
        while (added < buffButtonText.Length)
        {
            int val = (int) (Random.value * buffs.Length);
            displayBuff[added] = buffs[val];
            buffButtonText[added].text = buffs[val].name; 
            added++;
        }
    }
}
}
