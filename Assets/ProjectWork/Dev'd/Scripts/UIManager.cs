using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
public class UIManager : MonoBehaviour
{
    [SerializeField] private GameObject settingsPanel;
    public static UIManager instance;

    public Slider Master, SFX, BGM;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Awake()
    {
        if(instance == null)
        {
            instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
        }
    }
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
        AudioManager.instance.PlaySFX("Click");
        AudioManager.instance.BGMSource.Stop();
        SceneManager.LoadScene(1);  
    }

    public void OnSettingsClicked()
    {
        AudioManager.instance.PlaySFX("Click");
        settingsPanel.SetActive(true);
    }

    public void OnSettingsClose()
    {
        AudioManager.instance.PlaySFX("Click");
        settingsPanel.SetActive(false);
    }

    public void OnQuitClicked()
    {
        AudioManager.instance.PlaySFX("Click");
        Application.Quit();
        Debug.Log("Quit");
    }
}
