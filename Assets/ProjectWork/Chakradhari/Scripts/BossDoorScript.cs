using UnityEngine;

public class BossDoorScript : MonoBehaviour
{
    public int nextLevel = 2;
    void OnTriggerEnter(Collider other)
    {
        PlayerScript.haltPlayer();
        LevelLoader.instance.LoadLevel(nextLevel);
    }
}
