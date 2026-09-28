using UnityEngine;
using UnityEngine.SceneManagement;
using System.Collections;

public class LevelLoader : MonoBehaviour
{
    public Animator transition;
    public float transitionTime = 1f;
    public static LevelLoader instance;
    public bool hasWon = false;
    private bool isLoading;
    public string deathString = "player, YOU MUST NOT GIVE UP!\nSTAY DETERMINED TILL THE END...!";
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        if(instance == null)
        {
            instance = this;
            DontDestroyOnLoad(gameObject);
            transition.updateMode = AnimatorUpdateMode.UnscaledTime;
        }
        else
        {
            Destroy(gameObject);
        }
    }
    public void LoadNextLevel()
    {
        int currentSceneIndex = SceneManager.GetActiveScene().buildIndex;
        LoadLevel(currentSceneIndex + 1);
    }
    public void LoadEndingLevel()
    {
        hasWon = false;
        LoadLevel("ScoreSubmit");
    }
    public void LoadLevel(int levelIndex)
    {
        if (isLoading)
            return;

        isLoading = true;
        StartCoroutine(LoadLevelCo(levelIndex));
    }
    public void LoadLevel(string sceneName)
    {
        if (isLoading)
            return;

        isLoading = true;
        StartCoroutine(LoadLevelCo(sceneName));
    }
    IEnumerator LoadLevelCo(int levelIndex)
    {
        transition.SetTrigger("Load");
        AudioManager.instance?.FadeOutBGM(transitionTime);

        yield return new WaitForSecondsRealtime(transitionTime);

        AsyncOperation loadOperation =
            SceneManager.LoadSceneAsync(levelIndex);

        yield return loadOperation;

        transition.ResetTrigger("Load");
        transition.Play("Crossfade_start", 0, 0f);
        transition.Update(0f);
        yield return new WaitForSecondsRealtime(transitionTime);
        RestoreFloorControls();
        isLoading = false;
    }
    IEnumerator LoadLevelCo(string sceneName)
    {
        transition.SetTrigger("Load");
        AudioManager.instance?.FadeOutBGM(transitionTime);

        yield return new WaitForSecondsRealtime(transitionTime);

        AsyncOperation loadOperation = SceneManager.LoadSceneAsync(sceneName);
        yield return loadOperation;

        transition.ResetTrigger("Load");
        transition.Play("Crossfade_start", 0, 0f);
        transition.Update(0f);
        yield return new WaitForSecondsRealtime(transitionTime);
        RestoreFloorControls();
        isLoading = false;
    }

    private void RestoreFloorControls()
    {
        string sceneName = SceneManager.GetActiveScene().name;
        if ((sceneName == "RoomGen" || sceneName == "RoomGen_Floor2")
            && PlayerScript.ps != null && !PlayerScript.ps.IsDead)
            PlayerScript.ps.SetControlsEnabled(true);
    }
}
