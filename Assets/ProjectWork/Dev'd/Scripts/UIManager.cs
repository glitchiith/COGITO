using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Video;
using UnityEngine.InputSystem;
public class UIManager : MonoBehaviour
{
    [SerializeField] private GameObject settingsPanel;
    [SerializeField] private GameObject tutorialPanel;
    [SerializeField] private GameObject playPanel;
    void Update()
    {
        if (Keyboard.current == null
            || (!Keyboard.current.spaceKey.wasPressedThisFrame && !Keyboard.current.pKey.wasPressedThisFrame))
            return;

        if (tutorialPanel.activeSelf)
            OnTutorialClose();
        else if (settingsPanel.activeSelf)
            OnSettingsClose();
    }
    void Start()
    {
        if (AudioManager.instance != null)
        {
            Master.SetValueWithoutNotify(AudioManager.instance.MasterLevel);
            BGM.SetValueWithoutNotify(AudioManager.instance.MusicLevel);
            SFX.SetValueWithoutNotify(AudioManager.instance.SFXLevel);
        }
        settingsPanel.SetActive(false);
        tutorialPanel.SetActive(false);
        playPanel.SetActive(true);
    }
    public static void PlayTutorialVideos(GameObject panel)
    {
        if (panel == null) return;

        foreach (VideoPlayer video in panel.GetComponentsInChildren<VideoPlayer>(true))
        {
            string fileName = video.name switch
            {
                "ShopTutorialVideo" => "shop.mp4",
                "HotbarTutorialVideo" => "hotbar.mp4",
                "ThrowableTutorialVideo" => "throwable.mp4",
                _ => null
            };
            if (fileName == null || !video.gameObject.activeInHierarchy) continue;

            video.playOnAwake = false;
            video.source = VideoSource.Url;
            video.url = Application.streamingAssetsPath.TrimEnd('/') + "/Tutorial/" + fileName;
            video.isLooping = true;
            video.Play();
        }
    }
    public static void StopTutorialVideos(GameObject panel)
    {
        if (panel == null) return;

        foreach (VideoPlayer video in panel.GetComponentsInChildren<VideoPlayer>(true))
        {
            if (video.name == "ShopTutorialVideo"
                || video.name == "HotbarTutorialVideo"
                || video.name == "ThrowableTutorialVideo")
                video.Stop();
        }
    }
    public Slider Master, SFX, BGM;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    public void MusicVolume()
    {
        AudioManager.instance.SetMusicLevel(BGM.value);
    }
    public void SFXVolume()
    {
        AudioManager.instance.SetSFXLevel(SFX.value);
    }
    public void MasterVolume()
    {
        AudioManager.instance.SetMasterLevel(Master.value);
    }
    public void OnPlayClicked()
    {
        ScoreManager.Instance.ResetScore();
        AudioManager.instance.PlaySFX("Button Click");
        LevelLoader.instance.LoadLevel(1);
    }
    public void OnSettingsClicked()
    {
        AudioManager.instance.PlaySFX("Button Click");
        settingsPanel.SetActive(true);
        playPanel.SetActive(false);
    }

    public void OnSettingsClose()
    {
        AudioManager.instance.PlaySFX("Button Click");
        settingsPanel.SetActive(false);
        playPanel.SetActive(true);
    }

    public void OnTutorialClicked()
    {
        AudioManager.instance.PlaySFX("Button Click");
        tutorialPanel.SetActive(true);
        PlayTutorialVideos(tutorialPanel);
        playPanel.SetActive(false);
    }

    public void OnTutorialClose()
    {
        AudioManager.instance.PlaySFX("Button Click");
        StopTutorialVideos(tutorialPanel);
        tutorialPanel.SetActive(false);
        playPanel.SetActive(true);
    }


    public void OnQuitClicked()
    {
        AudioManager.instance.PlaySFX("Button Click");
        Application.Quit();
        Debug.Log("Quit");
    }
}
