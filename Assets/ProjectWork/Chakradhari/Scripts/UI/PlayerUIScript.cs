using System.Collections.Generic;
using UnityEngine;

public class PlayerUIScript : MonoBehaviour
{
    public PermanentBuffUI permanentBuffUI;
    public ActiveTemporaryBuffUI activeTemporaryBuffUI;
    void Start()
    {
        permanentBuffUI.UpdateUI();
        activeTemporaryBuffUI.UpdateUI();
    }
    public void updateUI(IReadOnlyList<Buff> storedTempBuff, IReadOnlyList<ActiveBuff> activeBuffs, float speed)
    {
        permanentBuffUI.UpdateUI();
        activeTemporaryBuffUI.UpdateUI();
    }
    public void ChangeHotBarItem(int change)
    {

    }
    // public Text[] tempBuffTextList;
    // public Text activeBuffText;
    // public Text speedText;
    // public Image[] hotBarHolders;
    // public Color normalHotbarHolderColor;
    // public Color selectedHotbarHolderColor;
    // int currentHotBar = 0;
    // int currentChange = 0;
    // public float hotBarTimer = 0.2f;
    // bool hotBarPressed = false;
    // public void Start()
    // {
    //     //UIController.getInstance().SetUI(UIState.player);
    //     hotBarHolders[currentHotBar].color = selectedHotbarHolderColor;
    // }
    // public void updateUI(IReadOnlyList<Buff> storedTempBuff, IReadOnlyList<ActiveBuff> activeBuffs, float speed)
    // {
    //     Debug.Log(storedTempBuff);
    //     for (var i = 0; i < storedTempBuff.Count; i++)
    //     {
    //         if (storedTempBuff[i] != null)
    //         {
    //             tempBuffTextList[i].text = (i + 1) + ". " + storedTempBuff[i].name;
    //         }
    //         else
    //         {
    //             tempBuffTextList[i].text = (i + 1) + ". Empty";
    //         }
    //     }
    //     speedText.text = "Speed: " + speed;
    //     string activeBuffFinalText = "";
    //     for (int i = 0; i < activeBuffs.Count; i++)
    //     {
    //         activeBuffFinalText += activeBuffs[i].Buff.BuffName + "\n";
    //     }
    //     activeBuffText.text = activeBuffFinalText;
    // }
    // public void ChangeHotBarItem(int change)
    // {
    //     currentHotBar += change;
    //     currentChange = change;
    //     if (!hotBarPressed)
    //     {
    //         StartCoroutine(StartHotBarChange());
    //     }
    //     if (currentHotBar >= hotBarHolders.Length)
    //     {
    //         currentHotBar = 0;
    //     }
    //     else if (currentHotBar < 0)
    //     {
    //         currentHotBar = hotBarHolders.Length - 1;
    //     }
    //     //Debug.Log("Called me to increase HotBarItemNumber");
    //     for (int i = 0; i < hotBarHolders.Length; i++)
    //     {
    //         if (i == currentHotBar)
    //         {
    //             hotBarHolders[i].color = selectedHotbarHolderColor;
    //         }
    //         else
    //         {
    //             hotBarHolders[i].color = normalHotbarHolderColor;
    //         }
    //     }
    // }
    // IEnumerator StartHotBarChange()
    // {
    //     float timer = 0f;
    //     hotBarPressed = true;
    //     while (true)
    //     {
    //         timer += Time.deltaTime;
    //         if (currentChange == 0)
    //         {
    //             hotBarPressed = false;
    //             yield break;
    //         }
    //         else if (timer > hotBarTimer)
    //         {
    //             timer = 0;
    //             if (currentChange != 0)
    //             {
    //                 ChangeHotBarItem(currentChange);
    //             }
    //             else
    //             {
    //                 hotBarPressed = false;
    //                 yield break;
    //             }
    //         }
    //         yield return null;
    //     }
    // }
}
