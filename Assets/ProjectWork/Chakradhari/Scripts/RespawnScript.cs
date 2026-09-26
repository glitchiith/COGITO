using System.Collections;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Video;

public class RespawnScript : MonoBehaviour
{
    public CameraScript cameraScript;
    public UIController uIController;
    public Slider HealthBar;
    public Slider HealthBarBackground;
    public ScrapUI scrapUI;
    public Boss1Script boss1Script;
    public Boss2Script boss2Script;
    public GameObject bossHud;
    public string webVideoFileName;
    // public PlayerStatsHUD playerStatsHUD;
    // public HotbarUI hotbarUI;
    // public PermanentBuffUI permanentBuffUI;
    // public ActiveTemporaryBuffUI activeTemporaryBuffUI;

    VideoPlayer vp;
    PlayerScript cutscenePlayer;
    UIController cutsceneUI;
    bool cutsceneActive;
    void Start()
    {
        PlayerScript player = PlayerScript.ps != null
            ? PlayerScript.ps
            : FindAnyObjectByType<PlayerScript>();
        if (player != null)
        {
            uIController = UIController.getInstance();
            player.AssignNewReferences(this);
            cameraScript.player = player.transform;
            if (scrapUI != null)
                scrapUI.resourceManager = player.resourceManager;
            player.healthScript.enabled = true;
            cameraScript.enabled = true;
            cameraScript.SetupOffsets(player.offset0);
            // playerStatsHUD.playerStats = player.GetComponent<PlayerStats>();
            // hotbarUI.hotbarManager = player.GetComponent<HotbarManager>();
            // permanentBuffUI.buffManager = player.GetComponent<BuffManager>();
            // activeTemporaryBuffUI.buffManager = player.GetComponent<BuffManager>();
            if (boss1Script != null)
            {
                boss1Script.player = player.transform;
            }else if (boss2Script != null)
            {
                boss2Script.player = player.transform;
            }
        }
        if (TryGetComponent(out VideoPlayer videoPlayer))
        {
            bool hasVideo = videoPlayer.clip != null;
#if UNITY_WEBGL && !UNITY_EDITOR
            if (!string.IsNullOrEmpty(webVideoFileName))
            {
                videoPlayer.source = VideoSource.Url;
                videoPlayer.url = Application.streamingAssetsPath + "/Cutscenes/" + webVideoFileName;
                hasVideo = true;
            }
#endif
            if (!hasVideo)
                return;

            vp = videoPlayer;
            cutscenePlayer = player;
            cutsceneUI = UIController.getInstance();
            cutsceneActive = true;

            if (cutscenePlayer != null)
                cutscenePlayer.SetControlsEnabled(false);
            if (cutsceneUI != null)
                cutsceneUI.gameObject.SetActive(false);
            if (bossHud != null)
                bossHud.SetActive(false);

            Time.timeScale = 0f;
            vp.prepareCompleted += OnCutscenePrepared;
            vp.loopPointReached += OnCutsceneFinished;
            vp.errorReceived += OnCutsceneError;
            vp.Prepare();
            StartCoroutine(GuardCutscene());
        }
    }
    void OnCutscenePrepared(VideoPlayer videoPlayer)
    {
        videoPlayer.Play();
    }
    void OnCutsceneFinished(VideoPlayer videoPlayer)
    {
        FinishCutscene();
    }
    void OnCutsceneError(VideoPlayer videoPlayer, string message)
    {
        Debug.LogError("[RespawnScript] Cutscene video failed: " + message, this);
        FinishCutscene();
    }
    IEnumerator GuardCutscene()
    {
        float deadline = Time.realtimeSinceStartup + 10f;
        while (cutsceneActive && !vp.isPrepared && Time.realtimeSinceStartup < deadline)
            yield return null;

        if (!cutsceneActive)
            yield break;
        if (!vp.isPrepared)
        {
            Debug.LogWarning("[RespawnScript] Cutscene preparation timed out.", this);
            FinishCutscene();
            yield break;
        }

        if (!vp.isPlaying)
            vp.Play();

        deadline = Time.realtimeSinceStartup + 5f;
        while (cutsceneActive && !vp.isPlaying && Time.realtimeSinceStartup < deadline)
            yield return null;

        if (!cutsceneActive)
            yield break;
        if (!vp.isPlaying)
        {
            Debug.LogWarning("[RespawnScript] Cutscene playback did not start.", this);
            FinishCutscene();
            yield break;
        }

        yield return new WaitForSecondsRealtime(Mathf.Max(5f, (float)vp.length + 3f));
        if (cutsceneActive)
        {
            Debug.LogWarning("[RespawnScript] Cutscene completion timed out.", this);
            FinishCutscene();
        }
    }
    void FinishCutscene()
    {
        if (!cutsceneActive)
            return;

        cutsceneActive = false;
        if (vp != null)
        {
            vp.prepareCompleted -= OnCutscenePrepared;
            vp.loopPointReached -= OnCutsceneFinished;
            vp.errorReceived -= OnCutsceneError;
            vp.Stop();
            vp.enabled = false;
        }
        Time.timeScale = 1f;

        if (cutsceneUI != null)
            cutsceneUI.gameObject.SetActive(true);
        if (bossHud != null)
            bossHud.SetActive(true);
        if (cutscenePlayer != null && !cutscenePlayer.IsDead)
            cutscenePlayer.SetControlsEnabled(true);
    }
    void OnDestroy()
    {
        if (vp != null)
        {
            vp.prepareCompleted -= OnCutscenePrepared;
            vp.loopPointReached -= OnCutsceneFinished;
            vp.errorReceived -= OnCutsceneError;
        }
        if (cutsceneActive)
            FinishCutscene();
    }
}
