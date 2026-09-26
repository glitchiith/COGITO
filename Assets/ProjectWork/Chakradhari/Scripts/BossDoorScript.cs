using UnityEngine;
using UnityEngine.SceneManagement;

public class BossDoorScript : MonoBehaviour
{
    public int nextLevel = 2;
    void OnTriggerEnter(Collider other)
    {
        if (!other.CompareTag("Player"))
            return;

        PlayerScript.haltPlayer();

        string currentScene = SceneManager.GetActiveScene().name;
        if (currentScene == "Boss1")
        {
            LevelLoader.instance.LoadNextLevel();
            return;
        }

        if (currentScene == "Boss2Final")
        {
            ScoreManager.Instance?.FinishRun(true, PlayerScript.ps);
            LevelLoader.instance.hasWon = true;
            LevelLoader.instance.LoadNextLevel();
            return;
        }

        LevelLoader.instance.LoadLevel(nextLevel);
    }
}
