using UnityEngine;
using UnityEngine.SceneManagement;
using System.Collections;

public class LevelLoader : MonoBehaviour
{
    public Animator transition;
    public float transitionTime = 1f;
    public static LevelLoader instance;
    public bool hasWon = false;
    public string deathString = "player, YOU MUST NOT GIVE UP!\nSTAY DETERMINED TILL THE END...!";
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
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
    public void LoadNextLevel()
    {
        int currentSceneIndex = SceneManager.GetActiveScene().buildIndex;
        LoadLevel(currentSceneIndex + 1);
    }
    public void LoadEndingLevel()
    {
        LoadLevel(5);
    }
    public void LoadLevel(int levelIndex)
    {
        StartCoroutine(LoadLevelCo(levelIndex));
    }
    public void LoadLevel(string sceneName)
    {
        StartCoroutine(LoadLevelCo(sceneName));
    }
    IEnumerator LoadLevelCo(int levelIndex)
    {
        transition.SetTrigger("Load");

        yield return new WaitForSecondsRealtime(transitionTime);

        AsyncOperation loadOperation =
            SceneManager.LoadSceneAsync(levelIndex);

        yield return loadOperation;

        transition.ResetTrigger("Load");
        transition.Play("Crossfade_start", 0, 0f);
        transition.Update(0f);
    }
    IEnumerator LoadLevelCo(string sceneName)
    {
        transition.SetTrigger("Load");

        yield return new WaitForSecondsRealtime(transitionTime);

        AsyncOperation loadOperation = SceneManager.LoadSceneAsync(sceneName);
        yield return loadOperation;

        transition.ResetTrigger("Load");
        transition.Play("Crossfade_start", 0, 0f);
        transition.Update(0f);
    }
}
