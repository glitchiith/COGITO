using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
public enum UIState
{
    player,
    pause,
    store,
    gameOver,
    setting,
    tutorial,
    confirmDialog,
    none
}
public class UIController : MonoBehaviour
{
    private static UIController Instance;
    private int currentUIIdx = 0;
    public GameObject[] UIStates;
    public PlayerUIScript playerUIScript;
    public PG_StoreUI storeUiScript;
    //public GameOverUI gameOverUI;
    IReadOnlyList<Buff> storedBuffList;
    IReadOnlyList<ActiveBuff> activeBuffsList;
    float speed;
    public Text toastText;
    public GameObject toastHolder;
    public float toastDelay = 2f;
    void Awake()
    {
        if (Instance != null)
        {
            Destroy(gameObject);
        }
        else
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }
    }
    void Start()
    {
        UpdatePlayerUI();
    }
    public static UIController getInstance()
    {
        return Instance;
    }
    public void SetUI(int idx)
    {
        if (idx == (int)UIState.none)
        {
            UIStates[currentUIIdx].SetActive(false);
        }
        if (UIStates[idx] != null)
        {
            //Debug.Log("Setting ui to " + idx + " Current " + currentUIIdx);
            UIStates[idx].SetActive(true);
            UIStates[currentUIIdx].SetActive(false);
            currentUIIdx = idx;
            if (currentUIIdx == (int)UIState.player)
            {
                UpdatePlayerUI();
            }
            else if (currentUIIdx == (int)UIState.store)
            {
                UpdateStoreUI();
            }
        }
        else
        {
            Debug.Log("[UIController] Didn't switched UI");
        }
    }
    public void SetPause(bool final)
    {
        UIStates[(int)UIState.player].SetActive(!final);
        UIStates[(int)UIState.pause].SetActive(final);
        currentUIIdx = (int)UIState.pause;
        Time.timeScale = final ? 0 : 1;
    }
    public void UpdateTempBuff(IReadOnlyList<Buff> storedBuffList, IReadOnlyList<ActiveBuff> activeBuffs, float speed)
    {
        this.storedBuffList = storedBuffList;
        this.activeBuffsList = activeBuffs;
        this.speed = speed;
        if (currentUIIdx == (int)UIState.player)
        {
            UpdatePlayerUI();
        }
    }
    public void UpdatePlayerUI()
    {
        Debug.Log("[UIController] UpdatePlayerUI()");
        playerUIScript.updateUI(storedBuffList, activeBuffsList, speed);
    }
    void UpdateStoreUI()
    {
        storeUiScript.AssignBuffs();
    }
    public void ShowInfoMessage(string text)
    {
        if (text != "")
        {
            Debug.Log("[UIController] ShowInfoMessage");
            toastHolder.SetActive(true);
            toastText.text = text;
            Invoke(nameof(StopInfoMessage), toastDelay);
        }
    }
    void StopInfoMessage()
    {
        Debug.Log("[UIController] StopInfoMessage");
        toastHolder.SetActive(false);
    }
    public void GameOver()
    {
        //SetUI((int)UIState.gameOver);
        //LevelLoader.instance.LoadLevel(2);
    }
}
