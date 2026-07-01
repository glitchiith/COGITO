using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class PlayerUIScript : MonoBehaviour
{
    public Text[] tempBuffTextList;
    public Text speedText;
    public void updateUI(IReadOnlyList<Buff> storedTempBuff, float speed)
    {
        for(var i=0;i<storedTempBuff.Count;i++)
        {
            if (storedTempBuff[i]!= null)
            {
                tempBuffTextList[i].text =(i+1) + ". " + storedTempBuff[i].name;
            }
            else
            {
                tempBuffTextList[i].text = (i+1)+". Empty";
            }
        }
        speedText.text = "Speed: " + speed;
    }
    public void ShowInfoText()
    {
        
    }
}
