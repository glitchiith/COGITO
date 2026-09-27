using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Video;
public class UIManager : MonoBehaviour
{
    [SerializeField] private GameObject settingsPanel;
    [SerializeField] private GameObject tutorialPanel;
    [SerializeField] private GameObject playPanel;
    void Start()
    {
        settingsPanel.SetActive(false);
        tutorialPanel.SetActive(false);
        playPanel.SetActive(true);
        AudioManager.instance.PlayBGM("MainMenu");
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
        AudioManager.instance.SetMusicVolume(BGM.value*Master.value);
    }
    public void SFXVolume()
    {
        AudioManager.instance.SetSFXVolume(SFX.value*Master.value);
    }
    public void MasterVolume()
    {
        AudioManager.instance.SetMusicVolume(BGM.value*Master.value);
        AudioManager.instance.SetSFXVolume(SFX.value*Master.value);
    }
    public void OnPlayClicked()
    {
        ScoreManager.Instance.ResetScore();
        AudioManager.instance.PlaySFX("Click");
        AudioManager.instance.BGMSource.Stop();
        LevelLoader.instance.LoadLevel(1);
    }
    public void OnSettingsClicked()
    {
        AudioManager.instance.PlaySFX("Click");
        settingsPanel.SetActive(true);
        playPanel.SetActive(false);
    }

    public void OnSettingsClose()
    {
        AudioManager.instance.PlaySFX("Click");
        settingsPanel.SetActive(false);
        playPanel.SetActive(true);
    }

    public void OnTutorialClicked()
    {
        AudioManager.instance.PlaySFX("Click");
        tutorialPanel.SetActive(true);
        PlayTutorialVideos(tutorialPanel);
        playPanel.SetActive(false);
    }

    public void OnTutorialClose()
    {
        AudioManager.instance.PlaySFX("Click");
        StopTutorialVideos(tutorialPanel);
        tutorialPanel.SetActive(false);
        playPanel.SetActive(true);
    }


    public void OnQuitClicked()
    {
        AudioManager.instance.PlaySFX("Click");
        Application.Quit();
        Debug.Log("Quit");
    }
}
