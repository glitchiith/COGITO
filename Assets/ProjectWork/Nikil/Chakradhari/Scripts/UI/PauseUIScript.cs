namespace Nikil.Chakradhari
{
using UnityEngine;

public class PauseUIScript : MonoBehaviour
{
    public GameObject pauseDisplay;
    public GameObject SettingsDisplay;
    public void SetSettings(bool final)
    {
        pauseDisplay.SetActive(!final);
        SettingsDisplay.SetActive(final);
    }
    void OnEnable()
    {
        pauseDisplay.SetActive(true);
    }
}
}
