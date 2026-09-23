using UnityEngine;
using UnityEngine.UI;

public class RespawnScript : MonoBehaviour
{
    public CameraScript cameraScript;
    public UIController uIController;
    public Slider HealthBar;
    public Slider HealthBarBackground;
    public ScrapUI scrapUI;
    void Start()
    {
        PlayerScript player = FindAnyObjectByType<PlayerScript>();
        if(player != null)
        {
            player.AssignNewReferences(this);
            cameraScript.player = player.transform;
            scrapUI.resourceManager = player.resourceManager;
        }
    }
}
