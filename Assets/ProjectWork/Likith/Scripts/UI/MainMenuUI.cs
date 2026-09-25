using UnityEngine;

public class MainMenuUI : MonoBehaviour
{
    [SerializeField] private GameObject settingsPanel;

    public void OnPlayClicked()
    {
        LevelLoader.instance.LoadLevel(1);
    }

    public void OnSettingsClicked()
    {
        settingsPanel.SetActive(true);
    }

    public void OnSettingsClose()
    {
        settingsPanel.SetActive(false);
    }

    public void OnQuitClicked()
    {
        Application.Quit();
        Debug.Log("Quit");
    }
}
