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
    // public PlayerStatsHUD playerStatsHUD;
    // public HotbarUI hotbarUI;
    // public PermanentBuffUI permanentBuffUI;
    // public ActiveTemporaryBuffUI activeTemporaryBuffUI;

    VideoPlayer vp;
    void Start()
    {
        PlayerScript player = PlayerScript.ps != null
            ? PlayerScript.ps
            : FindAnyObjectByType<PlayerScript>();
        if (player != null)
        {
            uIController = UIController.getInstance();
            if (uIController != null && player.uIController != null)
            {
                HealthBar = player.healthScript.healthBar;
                HealthBarBackground = player.healthScript.healthBarBackground;
            }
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
        if (TryGetComponent(out VideoPlayer vp))
        {
            Time.timeScale = 0;
            vp.Play();
            this.vp = vp;
            Invoke(nameof(StopPlay), (float)vp.length);
        }
    }
    void StopPlay()
    {
        if (vp != null)
        {
            vp.enabled = false;
            Time.timeScale = 1;
        }
    }
}
