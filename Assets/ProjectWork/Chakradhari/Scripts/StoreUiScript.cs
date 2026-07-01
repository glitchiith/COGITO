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
        //Debug.Log("Hi");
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
    public void StoreUI(bool show)
    {
        playerScript.SetInputActive(!show);
        gameObject.SetActive(show);
    }
}
