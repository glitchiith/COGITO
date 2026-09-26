using TMPro;
using UnityEngine;
using UnityEngine.UI;

[RequireComponent(typeof(Button), typeof(Image))]
public sealed class CameraRotationSetting : MonoBehaviour
{
    private const string PreferenceKey = "CameraRotationEnabled";

    [SerializeField] private TMP_Text label;
    [SerializeField] private Image background;

    public static bool Enabled => PlayerPrefs.GetInt(PreferenceKey, 0) != 0;

    private void OnEnable()
    {
        Refresh();
    }

    public void Toggle()
    {
        PlayerPrefs.SetInt(PreferenceKey, Enabled ? 0 : 1);
        PlayerPrefs.Save();
        Refresh();
    }

    private void Refresh()
    {
        if (label != null)
            label.text = Enabled ? "CAMERA ROTATION: ON" : "CAMERA ROTATION: OFF";

        if (background != null)
            background.color = Enabled
                ? new Color(0.25f, 0.72f, 0.42f, 1f)
                : new Color(0.73f, 0.38f, 0.43f, 1f);
    }
}
