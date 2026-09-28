using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using UnityEngine.InputSystem;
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
    [SerializeField] private GameObject[] pauseMenuControls;
    public PlayerUIScript playerUIScript;
    public PG_StoreUI storeUiScript;
    [SerializeField] private Slider masterVolumeSlider;
    [SerializeField] private Slider musicVolumeSlider;
    [SerializeField] private Slider sfxVolumeSlider;
    private PlayerScript pausedPlayer;
    private PlayerInput pausedPlayerInput;
    private GameObject pausedBossHud;
    private bool playerScriptWasEnabled;
    private bool playerInputWasEnabled;
    private bool pauseCaptured;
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
            SceneManager.sceneLoaded += OnSceneLoaded;
        }
    }
    void Start()
    {
        UpdatePlayerUI();
    }
    void Update()
    {
        if (Keyboard.current == null
            || (!Keyboard.current.spaceKey.wasPressedThisFrame && !Keyboard.current.pKey.wasPressedThisFrame))
            return;

        if (currentUIIdx == (int)UIState.player || currentUIIdx == (int)UIState.pause)
            SetPause(currentUIIdx == (int)UIState.player);
        else if (currentUIIdx == (int)UIState.setting
            || currentUIIdx == (int)UIState.tutorial
            || currentUIIdx == (int)UIState.confirmDialog)
            SetUI((int)UIState.pause);
    }
    public static UIController getInstance()
    {
        return Instance;
    }
    public void BindPlayer(PlayerScript player)
    {
        if (player == null)
            return;

        Slider foreground = null;
        Slider background = null;
        foreach (Slider slider in GetComponentsInChildren<Slider>(true))
        {
            if (slider.name == "PlayerHealth") foreground = slider;
            else if (slider.name == "PlayerHealthBackground") background = slider;
        }

        if (foreground == null || background == null)
            Debug.LogWarning("[UIController] Player health sliders are missing from the gameplay UI.", this);
        player.healthScript.BindHealthBars(foreground, background);

        PlayerStatsHUD statsHUD = GetComponentInChildren<PlayerStatsHUD>(true);
        if (statsHUD != null)
            statsHUD.BindPlayerStats(player.GetComponent<PlayerStats>());
        else
            Debug.LogWarning("[UIController] Player stats HUD is missing from the gameplay UI.", this);
    }
    private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        if (scene.name == "ScoreSubmit" || scene.name == "MainMenu1")
        {
            Time.timeScale = 1f;
            Destroy(gameObject);
        }
    }
    private void OnDestroy()
    {
        SceneManager.sceneLoaded -= OnSceneLoaded;
        if (Instance == this)
            Instance = null;
    }
    public void SetUI(int idx)
    {
        if (idx == (int)UIState.setting)
            SyncVolumeSliders();

        if (idx == (int)UIState.confirmDialog && currentUIIdx == (int)UIState.pause)
        {
            UIStates[idx].SetActive(true);
            SetPauseMenuControlsActive(false);
            currentUIIdx = idx;
            return;
        }

        if (idx == (int)UIState.pause && currentUIIdx == (int)UIState.confirmDialog)
        {
            UIStates[currentUIIdx].SetActive(false);
            UIStates[idx].SetActive(true);
            SetPauseMenuControlsActive(true);
            currentUIIdx = idx;
            return;
        }

        if (idx == (int)UIState.none)
        {
            UIStates[currentUIIdx].SetActive(false);
        }
        if (UIStates[idx] != null)
        {
            if (currentUIIdx == (int)UIState.tutorial && idx != currentUIIdx)
                UIManager.StopTutorialVideos(UIStates[currentUIIdx]);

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
            else if (currentUIIdx == (int)UIState.tutorial)
            {
                UIManager.PlayTutorialVideos(UIStates[currentUIIdx]);
            }
        }
        else
        {
            Debug.Log("[UIController] Didn't switched UI");
        }
    }
    private void SetPauseMenuControlsActive(bool active)
    {
        if (pauseMenuControls == null)
            return;

        foreach (GameObject control in pauseMenuControls)
        {
            if (control != null)
                control.SetActive(active);
        }
    }
    public void SetPause(bool final)
    {
        if (final && !pauseCaptured)
        {
            pausedBossHud = GameObject.Find("Boss1Display") ?? GameObject.Find("Boss2Display");
            if (pausedBossHud != null)
                pausedBossHud.SetActive(false);

            pausedPlayer = PlayerScript.ps;
            if (pausedPlayer != null)
            {
                playerScriptWasEnabled = pausedPlayer.enabled;
                pausedPlayerInput = pausedPlayer.GetComponent<PlayerInput>();
                playerInputWasEnabled = pausedPlayerInput != null && pausedPlayerInput.enabled;
                pausedPlayer.SetControlsEnabled(false);
                pausedPlayer.enabled = false;
            }
            pauseCaptured = true;
        }
        else if (!final && pauseCaptured)
        {
            if (pausedBossHud != null)
                pausedBossHud.SetActive(true);
            pausedBossHud = null;

            if (pausedPlayer != null)
                pausedPlayer.enabled = playerScriptWasEnabled;
            if (pausedPlayerInput != null)
                pausedPlayerInput.enabled = playerInputWasEnabled;
            pausedPlayer = null;
            pausedPlayerInput = null;
            pauseCaptured = false;
        }

        UIStates[(int)UIState.player].SetActive(!final);
        UIStates[(int)UIState.pause].SetActive(final);
        currentUIIdx = final ? (int)UIState.pause : (int)UIState.player;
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
    public void UpdateMusicVolume()
    {
        AudioManager.instance.SetMusicLevel(musicVolumeSlider.value);
    }
    public void UpdateSFXVolume()
    {
        AudioManager.instance.SetSFXLevel(sfxVolumeSlider.value);
    }
    public void UpdateMasterVolume()
    {
        AudioManager.instance.SetMasterLevel(masterVolumeSlider.value);
    }
    private void SyncVolumeSliders()
    {
        if (AudioManager.instance == null)
            return;

        masterVolumeSlider.SetValueWithoutNotify(AudioManager.instance.MasterLevel);
        musicVolumeSlider.SetValueWithoutNotify(AudioManager.instance.MusicLevel);
        sfxVolumeSlider.SetValueWithoutNotify(AudioManager.instance.SFXLevel);
    }
    void UpdateStoreUI()
    {
        storeUiScript.EnsureStockAssigned();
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
    public void ReturnToMainMenu()
    {
        LevelLoader.instance.LoadLevel(0);
    }
}
