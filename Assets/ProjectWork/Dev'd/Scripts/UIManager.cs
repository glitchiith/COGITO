using UnityEngine;
using UnityEngine.UI;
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
        playPanel.SetActive(false);
    }

    public void OnTutorialClose()
    {
        AudioManager.instance.PlaySFX("Click");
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
